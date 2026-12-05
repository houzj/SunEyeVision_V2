
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_180042370(undefined8 param_1,undefined4 param_2,undefined4 param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  void *_Dst;
  longlong lVar6;
  undefined8 uVar7;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_128 [32];
  undefined4 local_108;
  undefined4 local_100;
  longlong local_f8;
  longlong *local_f0;
  void *local_e0;
  undefined2 local_d8 [8];
  undefined8 local_c8;
  undefined8 local_c0;
  undefined8 local_b8;
  undefined1 local_b0 [32];
  undefined2 local_90;
  undefined6 uStack_8e;
  undefined8 local_80;
  ulonglong local_78;
  undefined2 local_70;
  undefined6 uStack_6e;
  undefined8 local_60;
  ulonglong local_58;
  void *local_50 [3];
  ulonglong local_38;
  ulonglong local_30;
  
  local_b8 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_128;
  local_e0 = (void *)0x0;
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_18010aa90(&DAT_1802b2890,&local_f8,param_2);
  plVar3 = local_f0;
  if (local_f8 == 0) {
    iVar5 = -0x1ffffcfe;
    if (local_f0 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_f0 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_f0)(local_f0);
        LOCK();
        piVar2 = (int *)((longlong)plVar3 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_f0 + 8))();
        }
      }
    }
  }
  else {
    _Dst = operator_new(0x58484);
    local_e0 = _Dst;
    memset(_Dst,0,0x58484);
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    if ((DAT_1802b3ac8 & 1) == 0) {
      DAT_1802b3ac8 = DAT_1802b3ac8 | 1;
      FUN_1800b5450();
      atexit((_func_5014 *)&LAB_180202e80);
    }
    lVar6 = FUN_1800b6e80(&DAT_1802b3ad0,param_2);
    if (lVar6 == 0) {
      cVar4 = FUN_18001dbc0(4);
      if (cVar4 != '\0') {
        if ((DAT_1802b2218 & 1) == 0) {
          DAT_1802b2218 = DAT_1802b2218 | 1;
          _DAT_1802b2230 = 1;
          DAT_1802b2238 = 0;
          DAT_1802b2240 = 0;
          uRam00000001802b2248 = 0;
          DAT_1802b2250 = 0;
          uRam00000001802b2258 = 0;
          DAT_1802b2260 = 0;
          uRam00000001802b2268 = 0;
          _DAT_1802b2270 = 0;
          atexit(thunk_FUN_18001da80);
        }
        local_108 = 0x842;
        local_100 = param_2;
        FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] Module handle not found for input module id=%d",
                      "CUserModuleDelegate::GetModuleHandleById");
      }
      iVar5 = -0x1ffffcfe;
    }
    else {
      uVar7 = FUN_18001ec50(local_f8,local_b0);
      uVar7 = FUN_1800daaf0(&local_70,uVar7,DAT_1802a66c4 == 1);
      FUN_1800e6d50(extraout_XMM0_Da,&local_90,uVar7);
      if (7 < local_58) {
        operator_delete((void *)CONCAT62(uStack_6e,local_70));
      }
      local_58 = 7;
      local_60 = 0;
      local_70 = 0;
      local_c0 = 7;
      local_c8 = 0;
      local_d8[0] = 0;
      FUN_18003efa0(local_d8,&local_90,0,0xffffffffffffffff);
      FUN_1800dabb0(local_50,local_d8,1);
      if ((DAT_1802b3b28 & 1) == 0) {
        DAT_1802b3b28 = DAT_1802b3b28 | 1;
        atexit((_func_5014 *)&DAT_180202e90);
      }
      iVar5 = FUN_180125bb0();
      if (0xf < local_38) {
        operator_delete(local_50[0]);
      }
      if (iVar5 == 0) {
        iVar5 = FUN_180042760(param_1,param_3,_Dst);
      }
      if (7 < local_78) {
        operator_delete((void *)CONCAT62(uStack_8e,local_90));
      }
      local_78 = 7;
      local_80 = 0;
      local_90 = 0;
    }
    plVar3 = local_f0;
    if (local_f0 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_f0 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_f0)(local_f0);
        LOCK();
        piVar2 = (int *)((longlong)plVar3 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_f0 + 8))();
        }
      }
    }
    if (_Dst != (void *)0x0) {
      operator_delete(_Dst);
    }
  }
  return iVar5;
}

