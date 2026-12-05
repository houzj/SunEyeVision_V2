
bool FUN_1805904d0(ulonglong param_1,longlong param_2,ulonglong param_3)

{
  char cVar1;
  undefined4 uVar2;
  int iVar3;
  undefined8 uVar4;
  undefined *puVar5;
  ulonglong uStackX_8;
  
  uStackX_8 = param_1;
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar4 = FUN_18057a310();
    FUN_18057a4b0(uVar4,2,&UNK_1807cb1b0,&UNK_1807cb140,0x6f);
  }
  if ((param_2 == 0) || (param_3 == 0)) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 == '\0') {
      return false;
    }
    uVar4 = FUN_18057a310();
    uVar2 = 0x72;
    puVar5 = &UNK_1807cb198;
  }
  else {
    uStackX_8 = uStackX_8 & 0xffffffff00000000;
    uVar2 = FUN_180740980(param_2,param_3 & 0xffffffff,&uStackX_8);
    cVar1 = FUN_18057a5b0(2);
    if (cVar1 != '\0') {
      uVar4 = FUN_18057a310();
      FUN_18057a4b0(uVar4,2,&UNK_1807cb1f0,&UNK_1807cb140,0x77,uVar2);
    }
    iVar3 = FUN_180590af0();
    if (iVar3 == 0) {
      cVar1 = FUN_18057a5b0(2);
      if (cVar1 != '\0') {
        uVar4 = FUN_18057a310();
        FUN_18057a4b0(uVar4,2,&UNK_1807cb240,&UNK_1807cb140,0x7f);
      }
      return (int)uStackX_8 != 0;
    }
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 == '\0') {
      return false;
    }
    uVar4 = FUN_18057a310();
    uVar2 = 0x7b;
    puVar5 = &UNK_1807cb1c0;
  }
  FUN_18057a4b0(uVar4,4,puVar5,&UNK_1807cb140,uVar2);
  return false;
}

