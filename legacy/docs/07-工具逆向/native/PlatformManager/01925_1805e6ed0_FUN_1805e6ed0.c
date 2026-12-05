
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805e6ed0(longlong param_1,int param_2,byte param_3,byte param_4)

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
  undefined1 *puStack_d0;
  uint uStack_c8;
  uint uStack_c0;
  int iStack_b8;
  longlong *plStack_a8;
  longlong *plStack_a0;
  undefined8 uStack_98;
  undefined1 uStack_90;
  undefined7 uStack_8f;
  undefined8 uStack_80;
  ulonglong uStack_78;
  undefined1 uStack_70;
  undefined7 uStack_6f;
  undefined8 uStack_60;
  ulonglong uStack_58;
  ulonglong uStack_50;
  
  uStack_98 = 0xfffffffffffffffe;
  uStack_50 = _DAT_1808559e0 ^ (ulonglong)auStack_f8;
  LOCK();
  *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
  UNLOCK();
  uVar3 = *(undefined4 *)(param_1 + 0x7d420);
  uStack_58 = 0xf;
  uStack_60 = 0;
  uStack_70 = 0;
  FUN_180577de0(&uStack_70,&UNK_1807c90ad,0);
  puStack_d0 = &uStack_70;
  puStack_d8 = (undefined1 *)CONCAT44(puStack_d8._4_4_,uVar3);
  FUN_1806792c0();
  uStack_78 = 0xf;
  uStack_80 = 0;
  uStack_90 = 0;
  FUN_180577de0(&uStack_90,&UNK_1807c90ad,0);
  puVar8 = &uStack_70;
  if (0xf < uStack_58) {
    puVar8 = (undefined1 *)CONCAT71(uStack_6f,uStack_70);
  }
  puStack_d0 = (undefined1 *)((ulonglong)puStack_d0 & 0xffffffffffffff00);
  puStack_d8 = &uStack_90;
  iVar6 = FUN_1805de710(param_1,puVar8,uStack_60,uVar3);
  if (iVar6 == 0) {
    if (param_2 == 30000) {
      FUN_180699f60(param_1 + 0x7d490,param_3,param_4);
    }
    else {
      FUN_1805d6520(param_1,&plStack_a8,param_2);
      if (plStack_a8 == (longlong *)0x0) {
        cVar5 = FUN_18057a5b0(4);
        if (cVar5 != '\0') {
          uVar7 = FUN_18057a310();
          puStack_d0 = (undefined1 *)CONCAT44(puStack_d0._4_4_,param_2);
          puStack_d8 = (undefined1 *)CONCAT44(puStack_d8._4_4_,0x186a);
          FUN_18057a4b0(uVar7,4,&UNK_1807d9500,&UNK_1807d9530);
        }
        iVar6 = -0x1ffffcfe;
      }
      else {
        (**(code **)(*plStack_a8 + 0x108))(plStack_a8,param_3 != 0,param_4 != 0);
      }
      plVar4 = plStack_a0;
      if (plStack_a0 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_a0 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_a0)(plStack_a0);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_a0 + 8))();
          }
        }
      }
    }
  }
  if (0xf < uStack_78) {
    __3_YAXPEAX_Z(CONCAT71(uStack_8f,uStack_90));
  }
  uStack_90 = 0;
  uStack_80 = 0;
  uStack_78 = 0xf;
  if (0xf < uStack_58) {
    __3_YAXPEAX_Z(CONCAT71(uStack_6f,uStack_70));
  }
  cVar5 = FUN_18057a5b0(2);
  if (cVar5 != '\0') {
    uVar7 = FUN_18057a310();
    uStack_c0 = (uint)param_4;
    uStack_c8 = (uint)param_3;
    puStack_d0 = (undefined1 *)CONCAT44(puStack_d0._4_4_,param_2);
    puStack_d8 = (undefined1 *)CONCAT44(puStack_d8._4_4_,0x1878);
    iStack_b8 = iVar6;
    FUN_18057a4b0(uVar7,2,&UNK_1807d95f0,&UNK_1807d9530);
  }
  FUN_180745b60(uStack_50 ^ (ulonglong)auStack_f8);
  return;
}

