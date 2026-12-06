
int FUN_1806b7f40(longlong param_1,undefined8 *param_2)

{
  ulonglong uVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  undefined4 auStackX_18 [2];
  ulonglong uStackX_20;
  undefined8 uVar6;
  longlong lVar7;
  
  uVar6 = 0xfffffffffffffffe;
  lVar7 = param_1;
  if (param_1 != 0) {
    *(undefined1 *)(param_1 + 0x48) = 1;
    EnterCriticalSection(param_1 + 0x20);
  }
  uStackX_20 = 0;
  auStackX_18[0] = 0;
  iVar3 = FUN_1806b79c0(param_1,&uStackX_20,auStackX_18);
  uVar1 = uStackX_20;
  if (iVar3 == 0) {
    if (uStackX_20 < 0xffffffff) {
      if ((ulonglong)param_2[2] < uStackX_20) {
        FUN_180581f70(param_2,uStackX_20 - param_2[2],0);
      }
      else {
        param_2[2] = uStackX_20;
        puVar5 = param_2;
        if (0xf < (ulonglong)param_2[3]) {
          puVar5 = (undefined8 *)*param_2;
        }
        *(undefined1 *)((longlong)puVar5 + uStackX_20) = 0;
      }
      if (0xf < (ulonglong)param_2[3]) {
        param_2 = (undefined8 *)*param_2;
      }
      iVar3 = FUN_1806b7b70(param_1,param_2);
      if ((iVar3 != 0) && (cVar2 = FUN_18057a5b0(4), cVar2 != '\0')) {
        uVar6 = FUN_18057a310();
        FUN_18057a4b0(uVar6,4,&UNK_1807cd420,&UNK_1807edb30,0x399);
      }
      if (param_1 != 0) {
        LeaveCriticalSection(param_1 + 0x20);
        *(undefined1 *)(param_1 + 0x48) = 0;
      }
    }
    else {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar4 = FUN_18057a310();
        FUN_18057a4b0(uVar4,4,&UNK_1807edb00,&UNK_1807edb30,0x385,uVar1,uVar6,lVar7);
      }
      if (param_1 != 0) {
        LeaveCriticalSection(param_1 + 0x20);
        *(undefined1 *)(param_1 + 0x48) = 0;
      }
      iVar3 = -0x1fffffe6;
    }
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar6 = FUN_18057a310();
      FUN_18057a4b0(uVar6,4,&UNK_1807e64c8,&UNK_1807edb30,0x37d);
    }
    if (param_1 != 0) {
      LeaveCriticalSection(param_1 + 0x20);
      *(undefined1 *)(param_1 + 0x48) = 0;
    }
  }
  return iVar3;
}

