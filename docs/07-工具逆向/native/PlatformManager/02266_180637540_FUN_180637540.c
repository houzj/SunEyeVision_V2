
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180637540(undefined8 param_1,longlong param_2,int param_3,longlong param_4,
                  ulonglong param_5,ulonglong *param_6)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  undefined4 uVar5;
  undefined4 uVar6;
  undefined8 uVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  undefined1 auStack_108 [32];
  undefined1 *puStack_e8;
  undefined *puStack_e0;
  ulonglong uStack_d8;
  undefined1 *puStack_d0;
  longlong *plStack_c8;
  longlong *plStack_c0;
  undefined4 uStack_b8;
  undefined4 uStack_b4;
  undefined4 auStack_b0 [2];
  undefined8 uStack_a8;
  undefined1 uStack_a0;
  undefined7 uStack_9f;
  longlong lStack_90;
  ulonglong uStack_88;
  undefined1 uStack_80;
  undefined7 uStack_7f;
  longlong lStack_70;
  ulonglong uStack_68;
  undefined1 uStack_60;
  undefined7 uStack_5f;
  longlong lStack_50;
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_a8 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_108;
  if (((param_2 == 0) || (param_3 < 4)) || (param_4 == 0)) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar7 = FUN_18057a310();
      puStack_e0 = &UNK_1807e3248;
      puStack_e8 = (undefined1 *)CONCAT44(puStack_e8._4_4_,0x1e61);
      FUN_18057a4b0(uVar7,4,&UNK_1807cc748,&UNK_1807e34a8);
    }
  }
  else {
    cVar4 = FUN_18057a5b0(2);
    if (cVar4 != '\0') {
      uVar7 = FUN_18057a310();
      puStack_e8 = (undefined1 *)CONCAT44(puStack_e8._4_4_,0x1e62);
      FUN_18057a4b0(uVar7,2,&UNK_1807e3480,&UNK_1807e34a8);
    }
    uVar5 = atoi(param_2 + 5);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    FUN_1805d6520(0x180879580,&plStack_c8,uVar5);
    uVar9 = 0xffffffffffffffff;
    if (plStack_c8 == (longlong *)0x0) {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar7 = FUN_18057a310();
        puStack_e0 = (undefined *)CONCAT44(puStack_e0._4_4_,uVar5);
        puStack_e8 = (undefined1 *)CONCAT44(puStack_e8._4_4_,0x1e6c);
        FUN_18057a4b0(uVar7,4,&UNK_1807cd220,&UNK_1807e34a8);
      }
      plVar3 = plStack_c0;
      if (plStack_c0 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_c0 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_c0)(plStack_c0);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_c0 + 8))();
          }
        }
      }
      _snprintf(param_4,param_5 - 1,&UNK_1807d7c04,0xe0000302);
    }
    else {
      uVar5 = (**(code **)(*plStack_c8 + 0x58))(plStack_c8);
      uVar6 = (**(code **)(*plStack_c8 + 0xf0))(plStack_c8);
      auStack_b0[0] = 2;
      (**(code **)(*plStack_c8 + 0x78))(plStack_c8,&uStack_60,auStack_b0);
      uStack_b8 = 1;
      (**(code **)(*plStack_c8 + 0x78))(plStack_c8,&uStack_a0,&uStack_b8);
      uStack_b4 = 3;
      (**(code **)(*plStack_c8 + 0x78))(plStack_c8,&uStack_80,&uStack_b4);
      uVar8 = lStack_50 + 0x20 + lStack_70 + lStack_90;
      *param_6 = uVar8;
      if (param_5 < uVar8) {
        cVar4 = FUN_18057a5b0(4);
        if (cVar4 != '\0') {
          uVar7 = FUN_18057a310();
          uStack_d8 = param_5;
          puStack_e0 = (undefined *)*param_6;
          puStack_e8 = (undefined1 *)CONCAT44(puStack_e8._4_4_,0x1e7b);
          FUN_18057a4b0(uVar7,4,&UNK_1807e3598,&UNK_1807e34a8);
        }
        if (0xf < uStack_68) {
          __3_YAXPEAX_Z(CONCAT71(uStack_7f,uStack_80));
        }
        uStack_68 = 0xf;
        lStack_70 = 0;
        uStack_80 = 0;
        if (0xf < uStack_88) {
          __3_YAXPEAX_Z(CONCAT71(uStack_9f,uStack_a0));
        }
        uStack_88 = 0xf;
        lStack_90 = 0;
        uStack_a0 = 0;
        if (0xf < uStack_48) {
          __3_YAXPEAX_Z(CONCAT71(uStack_5f,uStack_60));
        }
        plVar3 = plStack_c0;
        uStack_48 = 0xf;
        lStack_50 = 0;
        uStack_60 = 0;
        if (plStack_c0 != (longlong *)0x0) {
          LOCK();
          plVar1 = plStack_c0 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plStack_c0)(plStack_c0);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plStack_c0 + 8))();
            }
          }
        }
        goto code_r0x000180637991;
      }
      puStack_d0 = &uStack_80;
      if (0xf < uStack_68) {
        puStack_d0 = (undefined1 *)CONCAT71(uStack_7f,uStack_80);
      }
      puStack_e0 = &uStack_a0;
      if (0xf < uStack_88) {
        puStack_e0 = (undefined *)CONCAT71(uStack_9f,uStack_a0);
      }
      puStack_e8 = &uStack_60;
      if (0xf < uStack_48) {
        puStack_e8 = (undefined1 *)CONCAT71(uStack_5f,uStack_60);
      }
      uStack_d8 = CONCAT44(uStack_d8._4_4_,uVar6);
      _snprintf(param_4,param_5 - 1,&UNK_1807e3580,uVar5);
      if (0xf < uStack_68) {
        __3_YAXPEAX_Z(CONCAT71(uStack_7f,uStack_80));
      }
      uStack_68 = 0xf;
      lStack_70 = 0;
      uStack_80 = 0;
      if (0xf < uStack_88) {
        __3_YAXPEAX_Z(CONCAT71(uStack_9f,uStack_a0));
      }
      uStack_88 = 0xf;
      lStack_90 = 0;
      uStack_a0 = 0;
      if (0xf < uStack_48) {
        __3_YAXPEAX_Z(CONCAT71(uStack_5f,uStack_60));
      }
      plVar3 = plStack_c0;
      uStack_48 = 0xf;
      lStack_50 = 0;
      uStack_60 = 0;
      if (plStack_c0 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_c0 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_c0)(plStack_c0);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_c0 + 8))();
          }
        }
      }
    }
    do {
      uVar9 = uVar9 + 1;
    } while (*(char *)(param_4 + uVar9) != '\0');
    *param_6 = uVar9;
    cVar4 = FUN_18057a5b0(2);
    if (cVar4 != '\0') {
      uVar7 = FUN_18057a310();
      puStack_e8 = (undefined1 *)CONCAT44(puStack_e8._4_4_,0x1e87);
      FUN_18057a4b0(uVar7,2,&UNK_1807dfcb8,&UNK_1807e34a8);
    }
  }
code_r0x000180637991:
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_108);
  return;
}

