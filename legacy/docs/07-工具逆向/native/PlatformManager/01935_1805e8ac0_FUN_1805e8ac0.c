
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805e8ac0(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  undefined4 uVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  undefined1 *puVar8;
  longlong *plVar9;
  undefined1 auStack_d8 [32];
  undefined1 *puStack_b8;
  undefined *puStack_b0;
  undefined4 uStack_98;
  longlong lStack_90;
  longlong *plStack_88;
  undefined8 uStack_80;
  undefined1 uStack_78;
  undefined7 uStack_77;
  undefined8 uStack_68;
  ulonglong uStack_60;
  undefined1 uStack_58;
  undefined7 uStack_57;
  undefined8 uStack_48;
  ulonglong uStack_40;
  ulonglong uStack_38;
  
  uStack_80 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  LOCK();
  *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
  UNLOCK();
  uVar4 = *(undefined4 *)(param_1 + 0x7d420);
  uStack_60 = 0xf;
  uStack_68 = 0;
  uStack_78 = 0;
  FUN_180577de0(&uStack_78,&UNK_1807c90ad,0);
  uStack_98 = 0;
  puStack_b8 = &uStack_78;
  iVar6 = FUN_18067c7c0();
  if (iVar6 == 0) {
    uStack_40 = 0xf;
    uStack_48 = 0;
    uStack_58 = 0;
    FUN_180577de0(&uStack_58,&UNK_1807c90ad,0);
    puVar8 = &uStack_78;
    if (0xf < uStack_60) {
      puVar8 = (undefined1 *)CONCAT71(uStack_77,uStack_78);
    }
    puStack_b0 = (undefined *)CONCAT71(puStack_b0._1_7_,1);
    puStack_b8 = &uStack_58;
    iVar6 = FUN_1805de710(param_1,puVar8,uStack_68,uVar4);
    if (iVar6 == 0) {
      FUN_1805dd580(param_1,&lStack_90,uStack_98);
      if (lStack_90 == 0) {
        cVar5 = FUN_18057a5b0(4);
        if (cVar5 != '\0') {
          uVar7 = FUN_18057a310();
          puStack_b0 = (undefined *)CONCAT44(puStack_b0._4_4_,uStack_98);
          puStack_b8 = (undefined1 *)CONCAT44(puStack_b8._4_4_,0x19a8);
          FUN_18057a4b0(uVar7,4,&UNK_1807d97c8,&UNK_1807d9ad0);
        }
      }
      else {
        lVar3 = lStack_90 + 0x268;
        if (lVar3 != 0) {
          EnterCriticalSection(lVar3);
        }
        plVar9 = (longlong *)(lStack_90 + 0x290);
        FUN_1806a53f0(plVar9,*(undefined8 *)(*plVar9 + 8));
        *(longlong *)(*plVar9 + 8) = *plVar9;
        *(longlong *)*plVar9 = *plVar9;
        *(longlong *)(*plVar9 + 0x10) = *plVar9;
        *(undefined8 *)(lStack_90 + 0x298) = 0;
        if (lVar3 != 0) {
          LeaveCriticalSection(lVar3);
        }
        cVar5 = FUN_18057a5b0(2);
        if (cVar5 != '\0') {
          uVar7 = FUN_18057a310();
          puStack_b8 = (undefined1 *)CONCAT44(puStack_b8._4_4_,0x19ad);
          FUN_18057a4b0(uVar7,2,&UNK_1807d9aa8,&UNK_1807d9ad0);
        }
      }
      plVar9 = plStack_88;
      if (plStack_88 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_88 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_88)(plStack_88);
          LOCK();
          piVar2 = (int *)((longlong)plVar9 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_88 + 8))();
          }
        }
      }
    }
    else {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar7 = FUN_18057a310();
        puStack_b0 = &UNK_1807d8ff8;
        puStack_b8 = (undefined1 *)CONCAT44(puStack_b8._4_4_,0x19a2);
        FUN_18057a4b0(uVar7,4,&UNK_1807cc748,&UNK_1807d9ad0);
      }
    }
    if (0xf < uStack_40) {
      __3_YAXPEAX_Z(CONCAT71(uStack_57,uStack_58));
    }
    uStack_40 = 0xf;
    uStack_48 = 0;
    uStack_58 = 0;
  }
  else {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18057a310();
      puStack_b0 = &UNK_1807d9b00;
      puStack_b8 = (undefined1 *)CONCAT44(puStack_b8._4_4_,0x199f);
      FUN_18057a4b0(uVar7,4,&UNK_1807cc748,&UNK_1807d9ad0);
    }
  }
  if (0xf < uStack_60) {
    __3_YAXPEAX_Z(CONCAT71(uStack_77,uStack_78));
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_d8);
  return;
}

