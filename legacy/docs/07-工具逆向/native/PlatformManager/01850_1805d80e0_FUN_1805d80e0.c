
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805d80e0(longlong param_1,longlong *param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong *plVar4;
  longlong *plVar5;
  char cVar6;
  undefined8 uVar7;
  longlong lVar8;
  longlong *plVar9;
  longlong *plVar10;
  undefined1 auStack_148 [32];
  undefined4 uStack_128;
  longlong *plStack_118;
  undefined8 uStack_110;
  undefined8 uStack_108;
  undefined8 uStack_f8;
  undefined4 uStack_f0;
  undefined4 uStack_ec;
  undefined4 uStack_e8;
  undefined4 uStack_e4;
  undefined1 auStack_e0 [16];
  undefined8 uStack_d0;
  undefined8 uStack_c8;
  undefined1 auStack_c0 [16];
  undefined8 uStack_b0;
  undefined8 uStack_a8;
  undefined1 auStack_a0 [16];
  undefined8 uStack_90;
  undefined8 uStack_88;
  undefined1 auStack_80 [16];
  undefined8 uStack_70;
  undefined8 uStack_68;
  undefined1 auStack_60 [16];
  undefined8 uStack_50;
  undefined8 uStack_48;
  ulonglong uStack_38;
  
  uStack_108 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_148;
  plVar9 = (longlong *)*param_2;
  plVar10 = (longlong *)*plVar9;
  *plVar9 = (longlong)plVar9;
  *(longlong *)(*param_2 + 8) = *param_2;
  param_2[1] = 0;
  if (plVar10 != (longlong *)*param_2) {
    do {
      plVar9 = (longlong *)*plVar10;
      FUN_18059dba0(plVar10 + 2);
      __3_YAXPEAX_Z(plVar10);
      plVar10 = plVar9;
    } while (plVar9 != (longlong *)*param_2);
  }
  cVar6 = FUN_18057a5b0(0);
  if (cVar6 != '\0') {
    uVar7 = FUN_18057a310();
    uStack_128 = 0x61a;
    FUN_18057a4b0(uVar7,0,&UNK_1807d62e8,&UNK_1807d6170);
  }
  uStack_110 = 0;
  plStack_118 = (longlong *)FUN_18058c5d0();
  FUN_180699da0(param_1 + 0x7d490,&plStack_118);
  uStack_c8 = 0xf;
  uStack_d0 = 0;
  auStack_e0[0] = 0;
  uStack_a8 = 0xf;
  uStack_b0 = 0;
  auStack_c0[0] = 0;
  uStack_88 = 0xf;
  uStack_90 = 0;
  auStack_a0[0] = 0;
  uStack_68 = 0xf;
  uStack_70 = 0;
  auStack_80[0] = 0;
  uStack_48 = 0xf;
  uStack_50 = 0;
  auStack_60[0] = 0;
  uStack_f8 = 0;
  uStack_f0 = 0;
  uStack_e4 = 0xffffffff;
  FUN_180577de0(auStack_e0,&UNK_1807c90ad,0);
  FUN_180577de0(auStack_c0,&UNK_1807c90ad,0);
  FUN_180577de0(auStack_a0,&UNK_1807c90ad,0);
  FUN_180577de0(auStack_80,&UNK_1807c90ad,0);
  uStack_ec = 1;
  uStack_e8 = 1;
  FUN_180577de0(auStack_60,&UNK_1807c90ad,0);
  plVar10 = plStack_118;
  plVar9 = (longlong *)*plStack_118;
  do {
    if (plVar9 == plVar10) {
code_r0x0001805d8393:
      FUN_18059dba0(&uStack_f8);
      plVar9 = (longlong *)*plVar10;
      *plVar10 = (longlong)plVar10;
      plVar10[1] = (longlong)plVar10;
      if (plVar9 != plVar10) {
        do {
          plVar4 = (longlong *)*plVar9;
          plVar5 = (longlong *)plVar9[3];
          if (plVar5 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar5 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            plVar10 = plStack_118;
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar5)(plVar5);
              LOCK();
              piVar2 = (int *)((longlong)plVar5 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              plVar10 = plStack_118;
              if (*piVar2 == 0) {
                (**(code **)(*plVar5 + 8))(plVar5);
                plVar10 = plStack_118;
              }
            }
          }
          __3_YAXPEAX_Z(plVar9);
          plVar9 = plVar4;
        } while (plVar4 != plVar10);
      }
      __3_YAXPEAX_Z(plVar10);
      FUN_180745b60(uStack_38 ^ (ulonglong)auStack_148);
      return;
    }
    if (plVar9[2] != 0) {
      uStack_f8 = 0;
      uStack_f0 = 0;
      uStack_e4 = 0xffffffff;
      FUN_180577de0(auStack_e0,&UNK_1807c90ad,0);
      FUN_180577de0(auStack_c0,&UNK_1807c90ad,0);
      FUN_180577de0(auStack_a0,&UNK_1807c90ad,0);
      FUN_180577de0(auStack_80,&UNK_1807c90ad,0);
      uStack_ec = 1;
      uStack_e8 = 1;
      FUN_180577de0(auStack_60,&UNK_1807c90ad,0);
      (**(code **)(*(longlong *)plVar9[2] + 0x80))((longlong *)plVar9[2],&uStack_f8);
      lVar3 = *param_2;
      lVar8 = FUN_1805a3050();
      if (param_2[1] == 0x147ae147ae147ad) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
        goto code_r0x0001805d8393;
      }
      param_2[1] = param_2[1] + 1;
      *(longlong *)(lVar3 + 8) = lVar8;
      **(longlong **)(lVar8 + 8) = lVar8;
    }
    plVar9 = (longlong *)*plVar9;
  } while( true );
}

