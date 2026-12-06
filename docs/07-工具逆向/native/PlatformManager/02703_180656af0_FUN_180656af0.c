
undefined8 FUN_180656af0(longlong param_1,undefined8 *param_2)

{
  longlong lVar1;
  longlong *plVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  longlong *plStackX_8;
  undefined8 in_stack_ffffffffffffffd0;
  undefined4 uVar7;
  
  uVar7 = (undefined4)((ulonglong)in_stack_ffffffffffffffd0 >> 0x20);
  cVar3 = FUN_18057a5b0(2);
  if (cVar3 != '\0') {
    puVar6 = param_2;
    if (0xf < (ulonglong)param_2[3]) {
      puVar6 = (undefined8 *)*param_2;
    }
    uVar5 = FUN_18057a310();
    FUN_18057a4b0(uVar5,2,&UNK_1807e5308,&UNK_1807e5168,0x358,
                  CONCAT44(uVar7,*(undefined4 *)(param_1 + 0x50)),puVar6);
  }
  lVar1 = param_1 + 0x1d8;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  plStackX_8 = (longlong *)0x0;
  iVar4 = FUN_180656230(param_1,param_2,&plStackX_8);
  plVar2 = plStackX_8;
  if (iVar4 == 0) {
    *(longlong *)plStackX_8[1] = *plStackX_8;
    *(longlong *)(*plStackX_8 + 8) = plStackX_8[1];
    *(longlong *)(param_1 + 0x208) = *(longlong *)(param_1 + 0x208) + -1;
    FUN_1805966b0(plStackX_8 + 6);
    __3_YAXPEAX_Z(plVar2[6]);
    if (0xf < (ulonglong)plVar2[5]) {
      __3_YAXPEAX_Z(plVar2[2]);
    }
    plVar2[5] = 0xf;
    plVar2[4] = 0;
    *(undefined1 *)(plVar2 + 2) = 0;
    __3_YAXPEAX_Z(plVar2);
  }
  else {
    cVar3 = FUN_18057a5b0(3);
    if (cVar3 != '\0') {
      if (0xf < (ulonglong)param_2[3]) {
        param_2 = (undefined8 *)*param_2;
      }
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,3,&UNK_1807e5330,&UNK_1807e5168,0x35e,param_2);
    }
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return 0;
}

