using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CharacterCreator.Model
{
    internal class CharacterModel
    {
        int strength;
        int dexterity;
        int constitution;
        int intelligence;
        int wisdom;
        int charisma;
        string charImage;

        Random rng;
        public event EventHandler<CharacterEventArgs> CharacterChanged;
        public CharacterModel()
        {
            rng = new Random();
            strength = 0;
            dexterity = 0;
            constitution = 0;
            intelligence = 0;
            wisdom = 0;
            charisma = 0;
            charImage = "character1.webp";
        }
        public void CreateRandomCharacter()
        {
            strength = rng.Next(0, 101);
            dexterity = rng.Next(0, 101);
            constitution = rng.Next(0, 101);
            intelligence = rng.Next(0, 101);
            wisdom = rng.Next(0, 101);
            charisma = rng.Next(0, 101);
            charImage = $"character{rng.Next(1, 4)}.webp";
            OnNewCharacter();
        }
        public void OnNewCharacter()
        {
            CharacterChanged.Invoke(this, new CharacterEventArgs(strength, dexterity, constitution, intelligence, wisdom, charisma, charImage));
        }
        public void SetStrength(int value)
        {
            if (value >= 0 && value <= 100) strength = value;
        }
        public void SetDexterity(int value)
        {
            if (value >= 0 && value <= 100) dexterity = value;
        }
        public void SetConstitution(int value)
        {
            if (value >= 0 && value <= 100) constitution = value;
        }
        public void SetIntelligence(int value)
        {
            if (value >= 0 && value <= 100) intelligence = value;
        }
        public void SetWisdom(int value)
        {
            if (value >= 0 && value <= 100) wisdom = value;
        }
        public void SetCharisma(int value)
        {
            if (value >= 0 && value <= 100) charisma = value;
        }
        public void SetCharImage(string value)
        {
            charImage = value;
        }
    }
}
