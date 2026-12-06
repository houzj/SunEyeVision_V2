
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805f9100(undefined8 param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4,
                  undefined4 *param_5,undefined8 *param_6)

{
  longlong *plVar1;
  int *piVar2;
  char cVar3;
  undefined4 uVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  undefined1 auStack_d8 [32];
  undefined1 *puStack_b8;
  undefined4 uStack_b0;
  undefined4 uStack_a8;
  undefined4 uStack_a0;
  undefined4 uStack_98;
  undefined1 auStack_94 [4];
  longlong *plStack_90;
  longlong *plStack_88;
  longlong *plStack_80;
  longlong *plStack_78;
  undefined8 uStack_70;
  undefined8 auStack_68 [3];
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  puStack_b8 = auStack_94;
  FUN_1805f8300(param_1,&plStack_80,param_2,param_3);
  if (plStack_80 == (longlong *)0x0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_18057a310();
      puStack_b8 = (undefined1 *)CONCAT44(puStack_b8._4_4_,0x2728);
      uStack_b0 = param_3;
      FUN_18057a4b0(uVar5,4,&UNK_1807db7c0,&UNK_1807dc4c8);
    }
  }
  else {
    (**(code **)(*plStack_80 + 0x148))(plStack_80,&plStack_90,param_4);
    if (plStack_90 == (longlong *)0x0) {
      cVar3 = FUN_18057a5b0(3);
      if (cVar3 != '\0') {
        uVar5 = FUN_18057a310();
        puStack_b8 = (undefined1 *)CONCAT44(puStack_b8._4_4_,0x2730);
        uStack_b0 = param_2;
        uStack_a8 = param_3;
        uStack_a0 = param_4;
        FUN_18057a4b0(uVar5,3,&UNK_1807dc480,&UNK_1807dc4c8);
      }
    }
    else {
      uVar4 = (**(code **)(*plStack_90 + 0x58))();
      *param_5 = uVar4;
      uStack_98 = 1;
      puVar6 = (undefined8 *)(**(code **)(*plStack_90 + 0x78))(plStack_90,auStack_68,&uStack_98);
      if (param_6 != puVar6) {
        if (0xf < (ulonglong)param_6[3]) {
          __3_YAXPEAX_Z(*param_6);
        }
        param_6[3] = 0xf;
        param_6[2] = 0;
        *(undefined1 *)param_6 = 0;
        FUN_180581c90(param_6,puVar6);
      }
      if (0xf < uStack_50) {
        __3_YAXPEAX_Z(auStack_68[0]);
      }
    }
    if (plStack_88 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_88 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_88)(plStack_88);
        LOCK();
        piVar2 = (int *)((longlong)plStack_88 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_88 + 8))(plStack_88);
        }
      }
    }
  }
  if (plStack_78 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_78 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plStack_78)(plStack_78);
      LOCK();
      piVar2 = (int *)((longlong)plStack_78 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_78 + 8))(plStack_78);
      }
    }
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_d8);
  return;
}

