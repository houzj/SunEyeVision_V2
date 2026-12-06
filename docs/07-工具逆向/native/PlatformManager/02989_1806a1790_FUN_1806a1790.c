
undefined8
FUN_1806a1790(longlong param_1,undefined4 param_2,undefined8 param_3,ulonglong param_4,
             undefined8 param_5,undefined8 param_6)

{
  longlong lVar1;
  longlong *plVar2;
  undefined8 *puVar3;
  char cVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  longlong *plVar8;
  int iVar9;
  undefined8 in_stack_ffffffffffffffc8;
  undefined4 uVar11;
  undefined8 uVar10;
  undefined8 in_stack_ffffffffffffffd0;
  undefined4 uVar12;
  undefined8 *puStack_28;
  
  uVar12 = (undefined4)((ulonglong)in_stack_ffffffffffffffd0 >> 0x20);
  uVar11 = (undefined4)((ulonglong)in_stack_ffffffffffffffc8 >> 0x20);
  iVar9 = (int)param_3;
  if (iVar9 == 0) {
    lVar1 = param_1 + 0x28;
    if (lVar1 != 0) {
      EnterCriticalSection(lVar1);
    }
    plVar8 = (longlong *)**(longlong **)(param_1 + 0x50);
    if (plVar8 != *(longlong **)(param_1 + 0x50)) {
      do {
        plVar2 = (longlong *)plVar8[2];
        if (plVar2 != (longlong *)0x0) {
          (**(code **)(*plVar2 + 0x18))(plVar2,param_2,0,param_4 & 0xffffffff,param_5,param_6);
        }
        plVar8 = (longlong *)*plVar8;
      } while (plVar8 != (longlong *)*(longlong *)(param_1 + 0x50));
    }
    if (lVar1 != 0) {
      LeaveCriticalSection(lVar1);
    }
    uVar5 = 0;
  }
  else if (iVar9 == 1) {
    uVar5 = FUN_1806a1980();
  }
  else {
    if (&stack0x00000000 == (undefined1 *)0x28) {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar5 = FUN_18057a310();
        uVar10 = CONCAT44(uVar11,0xbb);
        FUN_18057a4b0(uVar5,4,&UNK_1807eacd8,&UNK_1807ead08,uVar10);
        uVar11 = (undefined4)((ulonglong)uVar10 >> 0x20);
      }
    }
    else {
      puVar3 = *(undefined8 **)(param_1 + 0x18);
      cVar4 = *(char *)((longlong)puVar3[1] + 0x19);
      puStack_28 = puVar3;
      puVar7 = (undefined8 *)puVar3[1];
      while (cVar4 == '\0') {
        if (*(int *)(puVar7 + 4) < iVar9) {
          puVar6 = (undefined8 *)puVar7[2];
          puVar7 = puStack_28;
        }
        else {
          puVar6 = (undefined8 *)*puVar7;
        }
        puStack_28 = puVar7;
        puVar7 = puVar6;
        cVar4 = *(char *)((longlong)puVar6 + 0x19);
      }
      if ((puStack_28 == puVar3) || (iVar9 < *(int *)(puStack_28 + 4))) {
        puStack_28 = puVar3;
      }
      if ((puStack_28 != puVar3) &&
         (plVar8 = *(longlong **)puStack_28[5], plVar8 != (longlong *)0x0)) {
        uVar5 = (**(code **)(*plVar8 + 0x18))(plVar8,param_2,param_3,param_4,param_5,param_6);
        return uVar5;
      }
    }
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807eb0e8,&UNK_1807eb118,CONCAT44(uVar11,0x171),
                    CONCAT44(uVar12,iVar9));
    }
    uVar5 = 0xe0000001;
  }
  return uVar5;
}

