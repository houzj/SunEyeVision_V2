
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805e7de0(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  longlong *plVar1;
  int *piVar2;
  undefined4 uVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  undefined1 *puVar8;
  undefined1 auStack_108 [32];
  undefined1 *puStack_e8;
  undefined *puStack_e0;
  undefined4 uStack_c8;
  longlong *plStack_c0;
  longlong *plStack_b8;
  undefined8 uStack_b0;
  undefined1 uStack_a8;
  undefined7 uStack_a7;
  undefined8 uStack_98;
  ulonglong uStack_90;
  undefined1 uStack_88;
  undefined7 uStack_87;
  undefined8 uStack_78;
  ulonglong uStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_b0 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_108;
  LOCK();
  *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
  UNLOCK();
  uVar3 = *(undefined4 *)(param_1 + 0x7d420);
  uStack_c8 = 0;
  uStack_70 = 0xf;
  uStack_78 = 0;
  uStack_88 = 0;
  FUN_180577de0(&uStack_88,&UNK_1807c90ad,0);
  uStack_90 = 0xf;
  uStack_98 = 0;
  uStack_a8 = 0;
  FUN_180577de0(&uStack_a8,&UNK_1807c90ad,0);
  puStack_e0 = &uStack_88;
  puStack_e8 = &uStack_a8;
  iVar6 = FUN_18067ac10();
  if (iVar6 == 0) {
    uStack_50 = 0xf;
    uStack_58 = 0;
    uStack_68 = 0;
    FUN_180577de0(&uStack_68,&UNK_1807c90ad,0);
    puVar8 = &uStack_88;
    if (0xf < uStack_70) {
      puVar8 = (undefined1 *)CONCAT71(uStack_87,uStack_88);
    }
    puStack_e0 = (undefined *)((ulonglong)puStack_e0 & 0xffffffffffffff00);
    puStack_e8 = &uStack_68;
    iVar6 = FUN_1805de710(param_1,puVar8,uStack_78,uVar3);
    uVar3 = uStack_c8;
    if (iVar6 == 0) {
      FUN_1805dd580(param_1,&plStack_c0,uStack_c8);
      if (plStack_c0 == (longlong *)0x0) {
        cVar5 = FUN_18057a5b0(4);
        if (cVar5 != '\0') {
          uVar7 = FUN_18057a310();
          puStack_e0 = (undefined *)CONCAT44(puStack_e0._4_4_,uVar3);
          puStack_e8 = (undefined1 *)CONCAT44(puStack_e8._4_4_,0x1923);
          FUN_18057a4b0(uVar7,4,&UNK_1807d97c8,&UNK_1807d97f0);
        }
      }
      else {
        puVar8 = &uStack_a8;
        if (0xf < uStack_90) {
          puVar8 = (undefined1 *)CONCAT71(uStack_a7,uStack_a8);
        }
        iVar6 = (**(code **)(*plStack_c0 + 0x168))(plStack_c0,puVar8,param_2,param_3);
        if (iVar6 == 0) {
          cVar5 = FUN_18057a5b0(0);
          if (cVar5 != '\0') {
            uVar7 = FUN_18057a310();
            puStack_e8 = (undefined1 *)CONCAT44(puStack_e8._4_4_,0x192a);
            FUN_18057a4b0(uVar7,0,&UNK_1807d98c0,&UNK_1807d97f0);
          }
        }
        else {
          cVar5 = FUN_18057a5b0(4);
          if (cVar5 != '\0') {
            uVar7 = FUN_18057a310();
            puStack_e0 = &UNK_1807d98e0;
            puStack_e8 = (undefined1 *)CONCAT44(puStack_e8._4_4_,0x1928);
            FUN_18057a4b0(uVar7,4,&UNK_1807cc748,&UNK_1807d97f0);
          }
        }
      }
      plVar4 = plStack_b8;
      if (plStack_b8 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_b8 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_b8)(plStack_b8);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_b8 + 8))();
          }
        }
      }
    }
    else {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar7 = FUN_18057a310();
        puStack_e0 = &UNK_1807d59d8;
        puStack_e8 = (undefined1 *)CONCAT44(puStack_e8._4_4_,0x191d);
        FUN_18057a4b0(uVar7,4,&UNK_1807cc748,&UNK_1807d97f0);
      }
    }
    if (0xf < uStack_50) {
      __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
    }
    uStack_50 = 0xf;
    uStack_58 = 0;
    uStack_68 = 0;
  }
  else {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18057a310();
      puStack_e0 = &UNK_1807d9818;
      puStack_e8 = (undefined1 *)CONCAT44(puStack_e8._4_4_,0x191a);
      FUN_18057a4b0(uVar7,4,&UNK_1807cc748,&UNK_1807d97f0);
    }
  }
  if (0xf < uStack_90) {
    __3_YAXPEAX_Z(CONCAT71(uStack_a7,uStack_a8));
  }
  uStack_90 = 0xf;
  uStack_98 = 0;
  uStack_a8 = 0;
  if (0xf < uStack_70) {
    __3_YAXPEAX_Z(CONCAT71(uStack_87,uStack_88));
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_108);
  return;
}

