
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806420e0(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  undefined8 uVar3;
  char cVar4;
  longlong lVar5;
  longlong *unaff_RBX;
  undefined1 auStack_1e8 [32];
  undefined8 uStack_1c8;
  undefined8 uStack_1c0;
  undefined8 uStack_1b8;
  undefined1 *puStack_1b0;
  undefined8 uStack_1a8;
  undefined8 uStack_1a0;
  undefined4 uStack_198;
  undefined4 uStack_194;
  undefined4 uStack_190;
  undefined4 uStack_18c;
  undefined4 uStack_188;
  undefined8 uStack_180;
  undefined8 uStack_178;
  undefined8 uStack_170;
  undefined8 uStack_168;
  undefined4 uStack_160;
  undefined4 uStack_15c;
  undefined4 uStack_158;
  undefined4 uStack_154;
  undefined8 uStack_150;
  undefined1 *puStack_148;
  undefined8 uStack_140;
  int iStack_138;
  undefined4 uStack_134;
  undefined8 uStack_130;
  undefined8 uStack_128;
  undefined *puStack_120;
  undefined1 *puStack_118;
  undefined8 uStack_110;
  undefined8 uStack_108;
  undefined1 auStack_100 [176];
  undefined8 uStack_50;
  undefined4 uStack_48;
  undefined4 uStack_44;
  undefined8 uStack_40;
  longlong lStack_38;
  longlong *plStack_30;
  ulonglong uStack_28;
  
  uStack_1a0 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_1e8;
  uStack_1c8 = 10000;
  do {
    uStack_130 = 0;
    uStack_110 = 0;
    puStack_120 = &UNK_1807e43e8;
    puStack_118 = auStack_100;
    uStack_108 = 0xb0;
    uStack_50 = 0;
    uStack_48 = 0;
    uStack_40 = 0;
    lStack_38 = 0;
    plStack_30 = (longlong *)0x0;
    cVar4 = FUN_180645960(param_1,&iStack_138,uStack_1c8);
    if (cVar4 == '\0') {
      if (*(longlong *)(param_1 + 0x80) != 0) {
        if (*(longlong **)(param_1 + 0x80) == (longlong *)0x0) {
          __Xbad_function_call_std__YAXXZ();
code_r0x0001806422e2:
          if (unaff_RBX != (longlong *)0x0) {
            LOCK();
            plVar1 = unaff_RBX + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*unaff_RBX)(unaff_RBX);
              LOCK();
              piVar2 = (int *)((longlong)unaff_RBX + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*unaff_RBX + 8))(unaff_RBX);
              }
            }
          }
          puStack_120 = &UNK_1807e43e8;
          if (puStack_118 != auStack_100) {
            __3_YAXPEAX_Z();
          }
          FUN_180745b60(uStack_28 ^ (ulonglong)auStack_1e8);
          return;
        }
        (**(code **)(**(longlong **)(param_1 + 0x80) + 0x10))();
      }
    }
    else if (iStack_138 == 0) {
      puStack_1b0 = puStack_118;
      uStack_1a8 = uStack_110;
      if (*(ulonglong *)(lStack_38 + 0x20) < 0x10) {
        lVar5 = lStack_38 + 8;
      }
      else {
        lVar5 = *(longlong *)(lStack_38 + 8);
      }
      uVar3 = *(undefined8 *)(lStack_38 + 0x18);
      uStack_1c0._0_4_ = (undefined4)lVar5;
      uStack_1c0._4_4_ = (undefined4)((ulonglong)lVar5 >> 0x20);
      uStack_1b8._0_4_ = (undefined4)uVar3;
      uStack_1b8._4_4_ = (undefined4)((ulonglong)uVar3 >> 0x20);
      uStack_198 = (undefined4)uStack_1c0;
      uStack_194 = uStack_1c0._4_4_;
      uStack_190 = (undefined4)uStack_1b8;
      uStack_18c = uStack_1b8._4_4_;
      uStack_188 = uStack_134;
      uStack_1c0 = lVar5;
      uStack_1b8 = uVar3;
      uStack_180 = _Xtime_get_ticks();
      GetCurrentThreadId();
      puStack_148 = puStack_1b0;
      uStack_140 = uStack_1a8;
      uStack_180 = uStack_130;
      uStack_178 = uStack_128;
      uStack_160 = (undefined4)uStack_50;
      uStack_15c = uStack_50._4_4_;
      uStack_158 = uStack_48;
      uStack_154 = uStack_44;
      uStack_150 = uStack_40;
      uStack_170 = 0;
      uStack_168 = 0;
      FUN_180642a90(lStack_38,&uStack_198);
    }
    else if (iStack_138 == 1) {
      FUN_180642b50(lStack_38);
    }
    else {
      unaff_RBX = plStack_30;
      if (iStack_138 == 2) goto code_r0x0001806422e2;
    }
    unaff_RBX = plStack_30;
    if (plStack_30 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_30 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_30)(plStack_30);
        LOCK();
        piVar2 = (int *)((longlong)unaff_RBX + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*unaff_RBX + 8))(unaff_RBX);
        }
      }
    }
    puStack_120 = &UNK_1807e43e8;
    if (puStack_118 != auStack_100) {
      __3_YAXPEAX_Z();
    }
  } while( true );
}

