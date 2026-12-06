
void FUN_1801d3e40(longlong param_1,undefined8 param_2,longlong *param_3,undefined8 param_4,
                  undefined8 param_5)

{
  int iVar1;
  undefined *puVar2;
  int iVar3;
  undefined4 uVar5;
  undefined8 uVar4;
  
  uVar4 = param_5;
  FUN_1801d3230();
  iVar1 = (**(code **)(*param_3 + 0x28))(param_3,param_2,param_4);
  FUN_1801d24c0(param_5,&DAT_180217d14,3);
  iVar3 = 0;
  if (0 < iVar1) {
    do {
      uVar5 = (undefined4)((ulonglong)uVar4 >> 0x20);
      if (0 < iVar3) {
        FUN_1801d24c0(param_5,&DAT_18022902c,2);
      }
      uVar4 = CONCAT44(uVar5,iVar3);
      FUN_1801d3350(param_1,param_2,param_3,param_4,uVar4,param_5);
      iVar3 = iVar3 + 1;
    } while (iVar3 < iVar1);
  }
  puVar2 = &DAT_180230710;
  if (*(char *)(param_1 + 4) == '\0') {
    puVar2 = &DAT_180217d18;
  }
  FUN_1801d24c0(param_5,puVar2,2);
  return;
}

