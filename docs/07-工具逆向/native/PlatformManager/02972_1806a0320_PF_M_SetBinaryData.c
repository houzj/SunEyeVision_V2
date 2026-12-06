
int PF_M_SetBinaryData(int param_1,longlong param_2,undefined8 param_3,undefined8 param_4,
                      undefined8 param_5)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  undefined8 in_stack_ffffffffffffffc8;
  undefined4 uVar4;
  
                    /* 0x6a0320  5  PF_M_SetBinaryData */
  uVar4 = (undefined4)((ulonglong)in_stack_ffffffffffffffc8 >> 0x20);
  if (param_1 == 0x423) {
    uVar3 = FUN_1806b0d40();
    if (param_2 == 0) {
      return -0x1fffffff;
    }
    iVar2 = FUN_1806b11a0(uVar3,param_2,param_3,param_4);
  }
  else if (param_1 == 0x42d) {
    iVar2 = FUN_18065aaf0(param_5,param_2,param_3,param_4,param_5);
    uVar4 = (undefined4)((ulonglong)param_5 >> 0x20);
  }
  else if (param_1 == 0x472) {
    if ((uRam00000001808f6ae8 & 1) == 0) {
      uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
      FUN_180602280();
      FUN_180745c88(&UNK_18075ed20);
    }
    iVar2 = FUN_1806349e0(0x1808f6af0,param_2,param_3,param_4);
  }
  else if (param_1 == 0x474) {
    if ((uRam00000001808f6ae8 & 1) == 0) {
      uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
      FUN_180602280();
      FUN_180745c88(&UNK_18075ed20);
    }
    iVar2 = FUN_1806358a0(0x1808f6af0,param_2,param_3,param_4);
  }
  else {
    if (param_1 != 0xbd2) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar3 = FUN_18057a310();
        FUN_18057a4b0(uVar3,4,&UNK_1807eaa30,&UNK_1807ea9e0,CONCAT44(uVar4,0x7b),param_1);
      }
      return -0x1ffffff9;
    }
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    iVar2 = FUN_1805f62e0(0x180879580,param_2,param_3,param_4);
  }
  if (iVar2 == 0) {
    if ((uRam00000001808f6ae8 & 1) == 0) {
      uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
      FUN_180602280();
      FUN_180745c88(&UNK_18075ed20);
    }
    cVar1 = FUN_18057a5b0(2);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      FUN_18057a4b0(uVar3,2,&UNK_1807e28c8,&UNK_1807e28e8,CONCAT44(uVar4,0x1ac3),1);
    }
    uRam0000000180976710 = 1;
  }
  return iVar2;
}

