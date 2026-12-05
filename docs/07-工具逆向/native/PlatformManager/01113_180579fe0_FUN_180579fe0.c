
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180579fe0(longlong *param_1,undefined8 *param_2,int param_3,char *param_4)

{
  longlong lVar1;
  uint uVar2;
  longlong *plVar3;
  undefined1 auStack_138 [32];
  longlong *plStack_118;
  undefined8 uStack_110;
  undefined8 uStack_108;
  undefined8 uStack_f8;
  undefined8 uStack_e8;
  undefined8 uStack_e0;
  undefined8 uStack_d8;
  undefined8 uStack_d0;
  undefined8 uStack_c0;
  undefined4 uStack_b8;
  undefined4 uStack_b4;
  undefined4 uStack_b0;
  undefined4 uStack_ac;
  int iStack_a8;
  undefined8 uStack_a0;
  ulonglong uStack_98;
  undefined8 uStack_90;
  undefined8 uStack_88;
  undefined8 uStack_80;
  undefined8 uStack_78;
  undefined8 uStack_70;
  undefined4 uStack_68;
  undefined4 uStack_64;
  undefined4 uStack_60;
  undefined4 uStack_5c;
  ulonglong uStack_18;
  
  uStack_c0 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_138;
  plStack_118 = param_1;
  if ((int)param_1[8] <= param_3) {
    if (*param_4 == '\0') {
      uStack_108 = 0;
    }
    else {
      uStack_108 = -1;
      do {
        uStack_108 = uStack_108 + 1;
      } while (param_4[uStack_108] != '\0');
    }
    if ((ulonglong)param_1[4] < 0x10) {
      plVar3 = param_1 + 1;
    }
    else {
      plVar3 = (longlong *)param_1[1];
    }
    lVar1 = param_1[3];
    uStack_d8 = *param_2;
    uStack_d0 = param_2[1];
    uStack_f8 = param_2[2];
    uStack_e8._0_4_ = SUB84(plVar3,0);
    uStack_e8._4_4_ = (undefined4)((ulonglong)plVar3 >> 0x20);
    uStack_e0._0_4_ = (undefined4)lVar1;
    uStack_e0._4_4_ = (undefined4)((ulonglong)lVar1 >> 0x20);
    uStack_b8 = (undefined4)uStack_e8;
    uStack_b4 = uStack_e8._4_4_;
    uStack_b0 = (undefined4)uStack_e0;
    uStack_ac = uStack_e0._4_4_;
    uStack_110 = param_4;
    uStack_e8 = plVar3;
    uStack_e0 = lVar1;
    iStack_a8 = param_3;
    uStack_a0 = _Xtime_get_ticks();
    uVar2 = GetCurrentThreadId();
    uStack_98 = (ulonglong)uVar2;
    uStack_90 = 0;
    uStack_88 = 0;
    uStack_80 = uStack_d8;
    uStack_78 = uStack_d0;
    uStack_70 = uStack_f8;
    uStack_68 = (undefined4)uStack_110;
    uStack_64 = uStack_110._4_4_;
    uStack_60 = (undefined4)uStack_108;
    uStack_5c = uStack_108._4_4_;
    (**(code **)(*param_1 + 0x10))(param_1,&uStack_b8);
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_138);
  return;
}

