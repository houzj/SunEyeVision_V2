
undefined8 FUN_180657da0(longlong param_1,undefined8 *param_2,undefined8 *param_3)

{
  longlong lVar1;
  undefined8 *puVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  longlong lStackX_8;
  
  lVar1 = param_1 + 0x1d8;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  uVar5 = 0;
  lStackX_8 = 0;
  iVar4 = FUN_180656230(param_1,param_2,&lStackX_8);
  if (iVar4 == 0) {
    if (param_3 != (undefined8 *)(lStackX_8 + 0x30)) {
      puVar2 = *(undefined8 **)(lStackX_8 + 0x30);
      FUN_1805a2570(param_3,*puVar2,puVar2);
    }
  }
  else {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      if (0xf < (ulonglong)param_2[3]) {
        param_2 = (undefined8 *)*param_2;
      }
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807e52a8,&UNK_1807e5630,0x446,*(undefined4 *)(param_1 + 0x50),
                    param_2);
    }
    uVar5 = 0xe0000001;
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return uVar5;
}

