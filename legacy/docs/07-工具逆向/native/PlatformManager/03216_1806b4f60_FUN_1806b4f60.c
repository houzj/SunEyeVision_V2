
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806b4f60(longlong *param_1,undefined4 param_2,undefined8 *param_3,undefined8 param_4,
                  ulonglong param_5,char param_6)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  longlong lVar7;
  undefined8 *puVar8;
  undefined1 *puVar9;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar10;
  undefined4 extraout_XMM0_Da_00;
  undefined1 auStack_e8 [32];
  ulonglong uStack_c8;
  undefined4 uStack_c0;
  undefined8 *puStack_b8;
  ulonglong uStack_b0;
  undefined8 uStack_a8;
  longlong *plStack_a0;
  undefined4 uStack_98;
  undefined4 uStack_90;
  undefined8 uStack_88;
  undefined8 *puStack_80;
  undefined8 uStack_78;
  longlong *plStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_78 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  uStack_98 = param_2;
  uStack_90 = param_2;
  uStack_88 = param_4;
  puStack_80 = param_3;
  if (param_3[2] == 0) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_c8 = CONCAT44(uStack_c8._4_4_,0x2c);
      FUN_18057a4b0(uVar6,4,&UNK_1807ed5e8,&UNK_1807ed600);
    }
  }
  else {
    if (param_6 == '\0') {
      FUN_1806b6480(param_1,param_3);
    }
    plStack_70 = param_1;
    if (param_1 != (longlong *)0x0) {
      *(undefined1 *)(param_1 + 9) = 1;
      EnterCriticalSection(param_1 + 4);
    }
    lVar7 = (**(code **)(*param_1 + 0x28))(param_1);
    if (lVar7 == 0) {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar6 = FUN_18057a310();
        uStack_c8 = CONCAT44(uStack_c8._4_4_,0x3d);
        FUN_18057a4b0(uVar6,4,&UNK_1807ed5d0,&UNK_1807ed600);
      }
      LeaveCriticalSection(param_1 + 4);
      *(undefined1 *)(param_1 + 9) = 0;
    }
    else if ((((param_6 == '\0') || (cRam0000000180879268 != '\0')) &&
             (0x32000 < uRam0000000180879270)) && (uRam0000000180879270 < param_5)) {
      cVar4 = FUN_18057a5b0(2);
      if (cVar4 != '\0') {
        puVar8 = param_3;
        if (0xf < (ulonglong)param_3[3]) {
          puVar8 = (undefined8 *)*param_3;
        }
        uVar6 = FUN_18057a310();
        uStack_b0 = param_5;
        uStack_c8 = CONCAT44(uStack_c8._4_4_,0x44);
        uStack_c0 = param_2;
        puStack_b8 = puVar8;
        FUN_18057a4b0(uVar6,2,&UNK_1807ed718,&UNK_1807ed600);
      }
      puVar8 = (undefined8 *)__2_YAPEAX_K_Z(0x40);
      if (puVar8 == (undefined8 *)0x0) {
        puVar8 = (undefined8 *)0x0;
      }
      else {
        *puVar8 = 0xffffffffffffffff;
        puVar8[1] = 0;
        puVar8[5] = 0xf;
        puVar8[4] = 0;
        *(undefined1 *)(puVar8 + 2) = 0;
        puVar8[7] = 0;
        puVar8[6] = 0x20000;
      }
      uStack_a8 = 0;
      plStack_a0 = (longlong *)0x0;
      uVar10 = FUN_1806b8c20(&uStack_a8,puVar8);
      FUN_1806b7280(uVar10,&uStack_68,param_2,param_3);
      puVar9 = &uStack_68;
      if (0xf < uStack_50) {
        puVar9 = (undefined1 *)CONCAT71(uStack_67,uStack_68);
      }
      iVar5 = FUN_1806aad70(uStack_a8,puVar9,uStack_88,param_5);
      if (iVar5 == 0) {
        FUN_1806b7380(param_1,param_3,&uStack_a8);
        if (0xf < uStack_50) {
          __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
        }
        plVar3 = plStack_a0;
        uStack_50 = 0xf;
        uStack_58 = 0;
        uStack_68 = 0;
        if (plStack_a0 != (longlong *)0x0) {
          LOCK();
          plVar1 = plStack_a0 + 1;
          lVar7 = *plVar1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)lVar7 == 1) {
            (**(code **)*plStack_a0)(plStack_a0);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            iVar5 = *piVar2;
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (iVar5 == 1) {
              (**(code **)(*plStack_a0 + 8))();
            }
          }
        }
        LeaveCriticalSection(param_1 + 4);
        *(undefined1 *)(param_1 + 9) = 0;
      }
      else {
        cVar4 = FUN_18057a5b0(4);
        uVar10 = extraout_XMM0_Da_00;
        if (cVar4 != '\0') {
          puVar8 = param_3;
          if (0xf < (ulonglong)param_3[3]) {
            puVar8 = (undefined8 *)*param_3;
          }
          uVar6 = FUN_18057a310();
          uStack_c0 = uStack_90;
          uStack_c8 = CONCAT44(uStack_c8._4_4_,0x4a);
          puStack_b8 = puVar8;
          uVar10 = FUN_18057a4b0(uVar6,4,&UNK_1807ed6e8,&UNK_1807ed600);
        }
        uStack_c8 = param_5;
        FUN_1806b5380(uVar10,lVar7,param_3,uStack_88);
        if (0xf < uStack_50) {
          __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
        }
        plVar3 = plStack_a0;
        uStack_50 = 0xf;
        uStack_58 = 0;
        uStack_68 = 0;
        if (plStack_a0 != (longlong *)0x0) {
          LOCK();
          plVar1 = plStack_a0 + 1;
          lVar7 = *plVar1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)lVar7 == 1) {
            (**(code **)*plStack_a0)(plStack_a0);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            iVar5 = *piVar2;
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (iVar5 == 1) {
              (**(code **)(*plStack_a0 + 8))();
            }
          }
        }
        LeaveCriticalSection(param_1 + 4);
        *(undefined1 *)(param_1 + 9) = 0;
      }
    }
    else {
      uStack_c8 = param_5;
      FUN_1806b5380(extraout_XMM0_Da,lVar7,param_3,param_4);
      LeaveCriticalSection(param_1 + 4);
      *(undefined1 *)(param_1 + 9) = 0;
    }
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_e8);
  return;
}

