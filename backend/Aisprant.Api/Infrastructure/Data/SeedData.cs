using Aisprant.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aisprant.Api.Infrastructure.Data;

public static class SeedData
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        var percentage = Guid.Parse("10000000-0000-0000-0000-000000000001");
        var profitLoss = Guid.Parse("10000000-0000-0000-0000-000000000002");
        var polity = Guid.Parse("10000000-0000-0000-0000-000000000003");
        var codingDecoding = Guid.Parse("10000000-0000-0000-0000-000000000004");
        var english = Guid.Parse("10000000-0000-0000-0000-000000000005");
        var history = Guid.Parse("10000000-0000-0000-0000-000000000006");
        var reasoning = Guid.Parse("10000000-0000-0000-0000-000000000007");
        var createdAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

        modelBuilder.Entity<Topic>().HasData(
            new Topic { Id = percentage, Name = "Percentage", Slug = "percentage", ParentTopic = "Quantitative Aptitude", CreatedAt = createdAt, UpdatedAt = createdAt },
            new Topic { Id = profitLoss, Name = "Profit & Loss", Slug = "profit-loss", ParentTopic = "Quantitative Aptitude", CreatedAt = createdAt, UpdatedAt = createdAt },
            new Topic { Id = polity, Name = "Polity", Slug = "polity", ParentTopic = "General Studies", CreatedAt = createdAt, UpdatedAt = createdAt },
            new Topic { Id = codingDecoding, Name = "Coding-Decoding", Slug = "coding-decoding", ParentTopic = "Reasoning", CreatedAt = createdAt, UpdatedAt = createdAt },
            new Topic { Id = english, Name = "English Grammar", Slug = "english-grammar", ParentTopic = "English", CreatedAt = createdAt, UpdatedAt = createdAt },
            new Topic { Id = history, Name = "History", Slug = "history", ParentTopic = "General Studies", CreatedAt = createdAt, UpdatedAt = createdAt },
            new Topic { Id = reasoning, Name = "Reasoning", Slug = "reasoning", ParentTopic = "Reasoning", CreatedAt = createdAt, UpdatedAt = createdAt }
        );

        modelBuilder.Entity<Question>().HasData(
            new Question
            {
                Id = Guid.Parse("20000000-0000-0000-0000-000000000001"),
                TopicId = percentage,
                Text = "What is 25% of 240?",
                TextHi = "240 का 25% कितना है?",
                OptionA = "40",
                OptionAHi = "40",
                OptionB = "50",
                OptionBHi = "50",
                OptionC = "60",
                OptionCHi = "60",
                OptionD = "80",
                OptionDHi = "80",
                CorrectAnswer = AnswerOption.C,
                Explanation = "25% is one-fourth. One-fourth of 240 is 60.",
                ExplanationHi = "25% एक-चौथाई होता है। 240 का एक-चौथाई 60 है।",
                Difficulty = Difficulty.Easy,
                Tags = "percentage,basic",
                CreatedAt = createdAt,
                UpdatedAt = createdAt
            },
            new Question
            {
                Id = Guid.Parse("20000000-0000-0000-0000-000000000002"),
                TopicId = profitLoss,
                Text = "A pen bought for Rs. 80 is sold for Rs. 100. What is the profit percent?",
                TextHi = "80 रुपये में खरीदा गया पेन 100 रुपये में बेचा गया। लाभ प्रतिशत क्या है?",
                OptionA = "20%",
                OptionAHi = "20%",
                OptionB = "25%",
                OptionBHi = "25%",
                OptionC = "30%",
                OptionCHi = "30%",
                OptionD = "40%",
                OptionDHi = "40%",
                CorrectAnswer = AnswerOption.B,
                Explanation = "Profit is 20. Profit percent = 20 / 80 x 100 = 25%.",
                ExplanationHi = "लाभ 20 है। लाभ प्रतिशत = 20 / 80 x 100 = 25%।",
                Difficulty = Difficulty.Easy,
                Tags = "profit-loss",
                CreatedAt = createdAt,
                UpdatedAt = createdAt
            },
            new Question
            {
                Id = Guid.Parse("20000000-0000-0000-0000-000000000003"),
                TopicId = percentage,
                Text = "If a number is increased by 20% and becomes 180, what was the original number?",
                TextHi = "यदि किसी संख्या में 20% वृद्धि के बाद वह 180 हो जाती है, मूल संख्या क्या थी?",
                OptionA = "120",
                OptionAHi = "120",
                OptionB = "140",
                OptionBHi = "140",
                OptionC = "150",
                OptionCHi = "150",
                OptionD = "160",
                OptionDHi = "160",
                CorrectAnswer = AnswerOption.C,
                Explanation = "120% of the original number is 180. Original number = 180 / 1.2 = 150.",
                ExplanationHi = "मूल संख्या का 120% = 180 है। मूल संख्या = 180 / 1.2 = 150।",
                Difficulty = Difficulty.Medium,
                Tags = "percentage",
                CreatedAt = createdAt,
                UpdatedAt = createdAt
            },
            new Question
            {
                Id = Guid.Parse("20000000-0000-0000-0000-000000000004"),
                TopicId = polity,
                Text = "Who is known as the guardian of the Constitution of India?",
                TextHi = "भारत के संविधान का संरक्षक किसे कहा जाता है?",
                OptionA = "Prime Minister",
                OptionAHi = "प्रधानमंत्री",
                OptionB = "Supreme Court",
                OptionBHi = "सर्वोच्च न्यायालय",
                OptionC = "President",
                OptionCHi = "राष्ट्रपति",
                OptionD = "Parliament",
                OptionDHi = "संसद",
                CorrectAnswer = AnswerOption.B,
                Explanation = "The Supreme Court protects constitutional supremacy through judicial review.",
                ExplanationHi = "सर्वोच्च न्यायालय न्यायिक समीक्षा के माध्यम से संविधान की सर्वोच्चता की रक्षा करता है।",
                Difficulty = Difficulty.Easy,
                Tags = "polity,constitution",
                CreatedAt = createdAt,
                UpdatedAt = createdAt
            },
            new Question
            {
                Id = Guid.Parse("20000000-0000-0000-0000-000000000005"),
                TopicId = codingDecoding,
                Text = "In a code, CAT is written as DBU. How is DOG written?",
                TextHi = "एक कोड में CAT को DBU लिखा जाता है। DOG कैसे लिखा जाएगा?",
                OptionA = "EPH",
                OptionAHi = "EPH",
                OptionB = "EQH",
                OptionBHi = "EQH",
                OptionC = "FPI",
                OptionCHi = "FPI",
                OptionD = "CNE",
                OptionDHi = "CNE",
                CorrectAnswer = AnswerOption.A,
                Explanation = "Each letter is shifted one step forward: D->E, O->P, G->H.",
                ExplanationHi = "हर अक्षर एक स्थान आगे बढ़ता है: D->E, O->P, G->H।",
                Difficulty = Difficulty.Easy,
                Tags = "reasoning,coding-decoding",
                CreatedAt = createdAt,
                UpdatedAt = createdAt
            },
            new Question
            {
                Id = Guid.Parse("20000000-0000-0000-0000-000000000006"),
                TopicId = english,
                Text = "Choose the correctly spelled word.",
                TextHi = "सही वर्तनी वाला शब्द चुनें।",
                OptionA = "Accomodate",
                OptionAHi = "Accomodate",
                OptionB = "Acommodate",
                OptionBHi = "Acommodate",
                OptionC = "Accommodate",
                OptionCHi = "Accommodate",
                OptionD = "Acomodate",
                OptionDHi = "Acomodate",
                CorrectAnswer = AnswerOption.C,
                Explanation = "The correct spelling is Accommodate, with double c and double m.",
                ExplanationHi = "सही वर्तनी Accommodate है, जिसमें double c और double m हैं।",
                Difficulty = Difficulty.Easy,
                Tags = "english,spelling",
                CreatedAt = createdAt,
                UpdatedAt = createdAt
            },
            new Question
            {
                Id = Guid.Parse("20000000-0000-0000-0000-000000000007"),
                TopicId = history,
                Text = "The Battle of Plassey was fought in which year?",
                TextHi = "प्लासी का युद्ध किस वर्ष लड़ा गया था?",
                OptionA = "1757",
                OptionAHi = "1757",
                OptionB = "1764",
                OptionBHi = "1764",
                OptionC = "1857",
                OptionCHi = "1857",
                OptionD = "1773",
                OptionDHi = "1773",
                CorrectAnswer = AnswerOption.A,
                Explanation = "The Battle of Plassey was fought in 1757.",
                ExplanationHi = "प्लासी का युद्ध 1757 में लड़ा गया था।",
                Difficulty = Difficulty.Easy,
                Tags = "history",
                CreatedAt = createdAt,
                UpdatedAt = createdAt
            }
        );
    }
}
