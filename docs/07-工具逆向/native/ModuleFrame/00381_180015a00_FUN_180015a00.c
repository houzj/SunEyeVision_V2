
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180015a00(longlong *param_1,undefined8 *param_2,int param_3,char *param_4)

{
  longlong lVar1;
  DWORD DVar2;
  longlong *plVar3;
  undefined1 auStack_138 [32];
  longlong *local_118;
  undefined8 local_110;
  undefined8 uStack_108;
  undefined8 local_f8;
  undefined8 local_e8;
  undefined8 uStack_e0;
  undefined8 local_d8;
  undefined8 uStack_d0;
  undefined8 local_c0;
  undefined4 local_b8;
  undefined4 uStack_b4;
  undefined4 uStack_b0;
  undefined4 uStack_ac;
  int local_a8;
  undefined8 local_a0;
  ulonglong local_98;
  undefined8 local_90;
  undefined8 local_88;
  undefined8 local_80;
  undefined8 uStack_78;
  undefined8 local_70;
  undefined4 local_68;
  undefined4 uStack_64;
  undefined4 uStack_60;
  undefined4 uStack_5c;
  ulonglong local_18;
  
  local_c0 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_138;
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
    local_d8 = *param_2;
    uStack_d0 = param_2[1];
    local_f8 = param_2[2];
    local_e8._0_4_ = SUB84(plVar3,0);
    local_e8._4_4_ = (undefined4)((ulonglong)plVar3 >> 0x20);
    uStack_e0._0_4_ = (undefined4)lVar1;
    uStack_e0._4_4_ = (undefined4)((ulonglong)lVar1 >> 0x20);
    local_b8 = (undefined4)local_e8;
    uStack_b4 = local_e8._4_4_;
    uStack_b0 = (undefined4)uStack_e0;
    uStack_ac = uStack_e0._4_4_;
    local_118 = param_1;
    local_110 = param_4;
    local_e8 = plVar3;
    uStack_e0 = lVar1;
    local_a8 = param_3;
    local_a0 = _Xtime_get_ticks();
    DVar2 = GetCurrentThreadId();
    local_98 = (ulonglong)DVar2;
    local_90 = 0;
    local_88 = 0;
    local_80 = local_d8;
    uStack_78 = uStack_d0;
    local_70 = local_f8;
    local_68 = (undefined4)local_110;
    uStack_64 = local_110._4_4_;
    uStack_60 = (undefined4)uStack_108;
    uStack_5c = uStack_108._4_4_;
    (**(code **)(*param_1 + 0x10))(param_1,&local_b8);
  }
  return;
}

