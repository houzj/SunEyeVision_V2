
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805e8280(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  undefined4 uVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  undefined1 *puVar8;
  undefined1 auStack_f8 [32];
  undefined1 *puStack_d8;
  undefined *puStack_d0;
  undefined4 uStack_b8;
  longlong *plStack_b0;
  longlong *plStack_a8;
  undefined8 uStack_a0;
  undefined1 uStack_98;
  undefined7 uStack_97;
  undefined8 uStack_88;
  ulonglong uStack_80;
  undefined1 uStack_78;
  undefined7 uStack_77;
  undefined8 uStack_68;
  ulonglong uStack_60;
  undefined1 uStack_58;
  undefined7 uStack_57;
  undefined8 uStack_48;
  ulonglong uStack_40;
  ulonglong uStack_38;
  
  uStack_a0 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_f8;
  LOCK();
  *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
  UNLOCK();
  uVar3 = *(undefined4 *)(param_1 + 0x7d420);
  uStack_60 = 0xf;
  uStack_68 = 0;
  uStack_78 = 0;
  FUN_180577de0(&uStack_78,&UNK_1807c90ad,0);
  uStack_b8 = 0;
  uStack_80 = 0xf;
  uStack_88 = 0;
  uStack_98 = 0;
  FUN_180577de0(&uStack_98,&UNK_1807c90ad,0);
  puStack_d0 = &uStack_78;
  puStack_d8 = &uStack_98;
  iVar6 = FUN_18067bfa0();
  if (iVar6 == 0) {
    uStack_40 = 0xf;
    uStack_48 = 0;
    uStack_58 = 0;
    FUN_180577de0(&uStack_58,&UNK_1807c90ad,0);
    puVar8 = &uStack_78;
    if (0xf < uStack_60) {
      puVar8 = (undefined1 *)CONCAT71(uStack_77,uStack_78);
    }
    puStack_d0 = (undefined *)CONCAT71(puStack_d0._1_7_,1);
    puStack_d8 = &uStack_58;
    iVar6 = FUN_1805de710(param_1,puVar8,uStack_68,uVar3);
    if (iVar6 == 0) {
      FUN_1805dd580(param_1,&plStack_b0,uStack_b8);
      if (plStack_b0 == (longlong *)0x0) {
        cVar5 = FUN_18057a5b0(4);
        if (cVar5 != '\0') {
          uVar7 = FUN_18057a310();
          puStack_d0 = (undefined *)CONCAT44(puStack_d0._4_4_,uStack_b8);
          puStack_d8 = (undefined1 *)CONCAT44(puStack_d8._4_4_,0x194d);
          FUN_18057a4b0(uVar7,4,&UNK_1807d97c8,&UNK_1807d9948);
        }
      }
      else {
        puVar8 = &uStack_98;
        if (0xf < uStack_80) {
          puVar8 = (undefined1 *)CONCAT71(uStack_97,uStack_98);
        }
        iVar6 = (**(code **)(*plStack_b0 + 0x170))(plStack_b0,puVar8);
        if (iVar6 == 0) {
          cVar5 = FUN_18057a5b0(0);
          if (cVar5 != '\0') {
            uVar7 = FUN_18057a310();
            puStack_d8 = (undefined1 *)CONCAT44(puStack_d8._4_4_,0x1954);
            FUN_18057a4b0(uVar7,0,&UNK_1807d9900,&UNK_1807d9948);
          }
        }
        else {
          cVar5 = FUN_18057a5b0(4);
          if (cVar5 != '\0') {
            uVar7 = FUN_18057a310();
            puStack_d0 = &UNK_1807d9928;
            puStack_d8 = (undefined1 *)CONCAT44(puStack_d8._4_4_,0x1952);
            FUN_18057a4b0(uVar7,4,&UNK_1807cc748,&UNK_1807d9948);
          }
        }
      }
      plVar4 = plStack_a8;
      if (plStack_a8 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_a8 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_a8)(plStack_a8);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_a8 + 8))();
          }
        }
      }
    }
    else {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar7 = FUN_18057a310();
        puStack_d0 = &UNK_1807d59d8;
        puStack_d8 = (undefined1 *)CONCAT44(puStack_d8._4_4_,0x1947);
        FUN_18057a4b0(uVar7,4,&UNK_1807cc748,&UNK_1807d9948);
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
      puStack_d0 = &UNK_1807d9978;
      puStack_d8 = (undefined1 *)CONCAT44(puStack_d8._4_4_,0x1944);
      FUN_18057a4b0(uVar7,4,&UNK_1807cc748,&UNK_1807d9948);
    }
  }
  if (0xf < uStack_80) {
    __3_YAXPEAX_Z(CONCAT71(uStack_97,uStack_98));
  }
  uStack_80 = 0xf;
  uStack_88 = 0;
  uStack_98 = 0;
  if (0xf < uStack_60) {
    __3_YAXPEAX_Z(CONCAT71(uStack_77,uStack_78));
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_f8);
  return;
}

