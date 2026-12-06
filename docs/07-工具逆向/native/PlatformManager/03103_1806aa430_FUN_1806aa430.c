
undefined4 FUN_1806aa430(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  char cVar1;
  int iVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  undefined *puVar6;
  undefined4 uVar7;
  
  iVar2 = SetFilePointerEx(param_2,param_3,0,0);
  if (iVar2 == 0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 == '\0') {
      return 0;
    }
    puVar5 = (undefined8 *)(param_1 + 0x10);
    if (0xf < *(ulonglong *)(param_1 + 0x28)) {
      puVar5 = (undefined8 *)*puVar5;
    }
    uVar3 = GetLastError();
    uVar4 = FUN_18057a310();
    puVar6 = &UNK_1807ec0f0;
    uVar7 = 0x45;
  }
  else {
    iVar2 = SetEndOfFile(param_2);
    if (iVar2 != 0) {
      return 1;
    }
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 == '\0') {
      return 0;
    }
    puVar5 = (undefined8 *)(param_1 + 0x10);
    if (0xf < *(ulonglong *)(param_1 + 0x28)) {
      puVar5 = (undefined8 *)*puVar5;
    }
    uVar3 = GetLastError();
    uVar4 = FUN_18057a310();
    puVar6 = &UNK_1807ec0b8;
    uVar7 = 0x40;
  }
  FUN_18057a4b0(uVar4,4,puVar6,&UNK_1807ec128,uVar7,puVar5,param_3,uVar3);
  return 0;
}

