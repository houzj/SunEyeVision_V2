
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined1 *
FUN_1801d30a0(undefined8 param_1,undefined1 *param_2,undefined8 param_3,undefined8 param_4,
             undefined8 *param_5)

{
  longlong *plVar1;
  undefined8 uVar2;
  undefined1 auStack_c8 [32];
  undefined4 local_a8;
  undefined *local_a0;
  undefined8 local_98;
  longlong local_70;
  longlong local_68;
  undefined *local_40;
  undefined8 local_38;
  ulonglong local_10;
  
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_c8;
  local_a8 = 0;
  if (*(char *)((longlong)param_5 + 0x44) == '\0') {
    if (*(int *)((longlong)param_5 + 0x3c) == 10) {
      uVar2 = *(undefined8 *)param_5[0xd];
    }
    else {
      uVar2 = *param_5;
    }
    *(undefined8 *)(param_2 + 0x10) = 0;
    *(undefined8 *)(param_2 + 0x18) = 0xf;
    *param_2 = 0;
    FUN_180006470(param_2,uVar2,0,0xffffffffffffffff);
  }
  else if ((((*(char *)(*(longlong *)(param_5[10] + 0x20) + 0x48) == '\0') ||
            (*(int *)((longlong)param_5 + 0x3c) != 0xb)) || (*(int *)(param_5 + 8) != 1)) ||
          (param_5[0xc] != param_5[0xd])) {
    local_38 = 1;
    local_40 = &DAT_18020cb94;
    plVar1 = (longlong *)param_5[1];
    local_70 = (longlong)plVar1;
    if (0xf < (ulonglong)plVar1[3]) {
      local_70 = *plVar1;
    }
    local_68 = plVar1[2];
    local_98 = 1;
    local_a0 = &DAT_18022ed60;
    FUN_1801aff90(param_2,&local_a0,&local_70,&local_40);
  }
  else {
    local_98 = 1;
    local_a0 = &DAT_18020cb94;
    plVar1 = *(longlong **)(param_5[0xd] + 8);
    local_70 = (longlong)plVar1;
    if (0xf < (ulonglong)plVar1[3]) {
      local_70 = *plVar1;
    }
    local_68 = plVar1[2];
    local_40 = &DAT_18022ed60;
    local_38 = 1;
    FUN_1801aff90(param_2,&local_40,&local_70,&local_a0);
  }
  return param_2;
}

