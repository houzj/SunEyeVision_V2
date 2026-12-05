
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_180058670(undefined4 param_1,undefined4 *param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined8 uVar4;
  undefined1 auStack_88 [32];
  longlong local_68;
  longlong *local_60;
  undefined8 local_58;
  void *local_50 [3];
  ulonglong local_38;
  void *local_30 [3];
  ulonglong local_18;
  ulonglong local_10;
  
  local_58 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_18010aa90(&DAT_1802b2890,&local_68,param_1);
  if (local_68 == 0) {
    uVar4 = 0xe0000302;
  }
  else {
    *param_2 = *(undefined4 *)(local_68 + 0x28);
    param_2[1] = *(undefined4 *)(local_68 + 0x2c);
    FUN_18001ec50(local_68,local_50);
    sprintf_s((char *)(param_2 + 2),0x40,"%s");
    if (0xf < local_38) {
      operator_delete(local_50[0]);
    }
    FUN_18001ec90(local_68,local_30);
    sprintf_s((char *)(param_2 + 0x12),0x100,"%s");
    if (0xf < local_18) {
      operator_delete(local_30[0]);
    }
    uVar4 = 0;
  }
  plVar3 = local_60;
  if (local_60 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_60 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_60)(local_60);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_60 + 8))();
      }
    }
  }
  return uVar4;
}

