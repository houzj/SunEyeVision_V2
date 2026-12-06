
undefined8 FUN_1806b83c0(longlong *param_1,undefined8 *param_2)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  longlong lVar4;
  longlong lVar5;
  longlong *plVar6;
  longlong lStackX_8;
  
  if (param_1 != (longlong *)0x0) {
    *(undefined1 *)(param_1 + 9) = 1;
    EnterCriticalSection(param_1 + 4);
  }
  lStackX_8 = FUN_1805b2d70(param_1 + 2,param_2);
  if ((lStackX_8 == param_1[2]) || (iVar2 = FUN_1805b2b90(param_2,lStackX_8 + 0x20), iVar2 < 0)) {
    lStackX_8 = param_1[2];
  }
  if (lStackX_8 == param_1[2]) {
    lVar4 = (**(code **)(*param_1 + 0x28))();
    if (lVar4 == 0) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar3 = FUN_18057a310();
        FUN_18057a4b0(uVar3,4,&UNK_1807ed5d0,&UNK_1807edc28,0x413);
      }
      LeaveCriticalSection(param_1 + 4);
      *(undefined1 *)(param_1 + 9) = 0;
      uVar3 = 0;
    }
    else {
      plVar6 = *(longlong **)(lVar4 + 0x28);
      if (plVar6 == (longlong *)0x0) goto code_r0x0001806b8500;
      do {
        plVar6 = plVar6 + 1;
code_r0x0001806b8500:
        if (*(longlong *)(lVar4 + 0x28) == 0) {
          lVar5 = 0;
        }
        else {
          lVar5 = *(longlong *)(lVar4 + 0x28) + 8;
        }
        if (plVar6 == (longlong *)(lVar5 + (longlong)*(int *)(lVar4 + 0x20) * 8)) {
          if (param_1 != (longlong *)0x0) {
            LeaveCriticalSection(param_1 + 4);
            *(undefined1 *)(param_1 + 9) = 0;
          }
          cVar1 = FUN_18057a5b0(1);
          if (cVar1 != '\0') {
            if (0xf < (ulonglong)param_2[3]) {
              param_2 = (undefined8 *)*param_2;
            }
            uVar3 = FUN_18057a310();
            FUN_18057a4b0(uVar3,1,&UNK_1807edd18,&UNK_1807edc28,0x428,param_2);
          }
          return 0;
        }
        iVar2 = FUN_1805b2b90(param_2,*(undefined8 *)(*plVar6 + 0x18));
      } while (iVar2 != 0);
      cVar1 = FUN_18057a5b0(0);
      if (cVar1 != '\0') {
        if (0xf < (ulonglong)param_2[3]) {
          param_2 = (undefined8 *)*param_2;
        }
        uVar3 = FUN_18057a310();
        FUN_18057a4b0(uVar3,0,&UNK_1807edd60,&UNK_1807edc28,0x41c,param_2);
      }
      if (param_1 != (longlong *)0x0) {
        LeaveCriticalSection(param_1 + 4);
        *(undefined1 *)(param_1 + 9) = 0;
      }
      uVar3 = 1;
    }
  }
  else {
    cVar1 = FUN_18057a5b0(0);
    if (cVar1 != '\0') {
      if (0xf < (ulonglong)param_2[3]) {
        param_2 = (undefined8 *)*param_2;
      }
      uVar3 = FUN_18057a310();
      FUN_18057a4b0(uVar3,0,&UNK_1807edc10,&UNK_1807edc28,0x40b,param_2);
    }
    LeaveCriticalSection(param_1 + 4);
    *(undefined1 *)(param_1 + 9) = 0;
    uVar3 = 1;
  }
  return uVar3;
}

