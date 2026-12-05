
undefined8
PF_M_GetBinaryData(int param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
                  undefined8 param_5)

{
  char cVar1;
  undefined8 uVar2;
  undefined8 in_stack_ffffffffffffffe8;
  undefined4 uVar3;
  
                    /* 0x6a0520  2  PF_M_GetBinaryData */
  uVar3 = (undefined4)((ulonglong)in_stack_ffffffffffffffe8 >> 0x20);
  if (param_1 < 0x476) {
    if (param_1 == 0x475) {
      if ((uRam00000001808f6ae8 & 1) == 0) {
        uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
        FUN_180602280();
        FUN_180745c88(&UNK_18075ed20);
      }
      uVar2 = FUN_180636100(0x1808f6af0,param_2,param_3,param_4,param_5);
      return uVar2;
    }
    if (param_1 == 0x424) {
      FUN_1806b0d40();
      uVar2 = FUN_1806b17f0();
      return uVar2;
    }
    if (param_1 == 0x425) {
      FUN_1806b0d40();
      uVar2 = FUN_1806b1f30();
      return uVar2;
    }
    if (param_1 == 0x426) {
      FUN_1806b0d40();
      uVar2 = FUN_1806b2e50();
      return uVar2;
    }
    if (param_1 == 0x42c) {
      uVar2 = FUN_180659280();
      return uVar2;
    }
    if (param_1 == 0x473) {
      uVar2 = FUN_180602790();
      uVar2 = FUN_180635220(uVar2,param_2,param_3,param_4,param_5);
      return uVar2;
    }
  }
  else {
    if (param_1 == 0x486) {
      uVar2 = FUN_1805d32d0();
      uVar2 = FUN_1805fa780(uVar2,param_2,param_3);
      return uVar2;
    }
    if ((param_1 == 0x487) || (param_1 == 0x48a)) {
      if ((uRam000000018087957c & 1) == 0) {
        uRam000000018087957c = uRam000000018087957c | 1;
        FUN_1805d2e40();
        FUN_180745c88(&UNK_18075ec30);
      }
      uVar2 = FUN_1805fa940(0x180879580,param_2,param_3,param_4,param_5);
      return uVar2;
    }
    if (param_1 == 0xbd3) {
      uVar2 = FUN_1805d32d0();
      uVar2 = FUN_1805f6750(uVar2,param_2,param_3,param_4,param_5);
      return uVar2;
    }
  }
  cVar1 = FUN_18057a5b0(4);
  if (cVar1 != '\0') {
    uVar2 = FUN_18057a310();
    FUN_18057a4b0(uVar2,4,&UNK_1807eaa30,&UNK_1807eaa18,CONCAT44(uVar3,0xb5),param_1);
  }
  return 0xe0000007;
}

