
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180176b10(longlong param_1,undefined8 param_2,undefined8 param_3,undefined4 param_4,
                  undefined8 param_5)

{
  undefined8 uVar1;
  undefined1 auStack_138 [32];
  undefined8 local_118;
  undefined8 local_108;
  undefined1 local_100;
  undefined7 uStack_ff;
  undefined8 local_f0;
  ulonglong local_e8;
  undefined1 local_e0;
  undefined7 uStack_df;
  undefined8 local_d0;
  ulonglong local_c8;
  undefined1 local_c0;
  undefined7 uStack_bf;
  undefined8 local_b0;
  ulonglong local_a8;
  undefined1 local_a0;
  undefined7 uStack_9f;
  undefined8 local_90;
  ulonglong local_88;
  undefined1 local_80;
  undefined7 uStack_7f;
  undefined8 local_70;
  ulonglong local_68;
  void *local_60 [3];
  ulonglong local_48;
  ulonglong local_40;
  
  local_108 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_138;
  if ((*(longlong *)(param_1 + 0x88) == 0) && (*(longlong *)(param_1 + 0xc0) == 0)) {
    uVar1 = FUN_18016e4c0(&local_e0,&DAT_18020ca24,param_5);
    local_118 = FUN_18001f730(&local_100,uVar1,"\" is not defined.");
    FUN_180176450(param_1,param_2,param_3,param_4);
    if (0xf < local_e8) {
      operator_delete((void *)CONCAT71(uStack_ff,local_100));
    }
    if (local_c8 < 0x10) {
      return;
    }
    local_60[0] = (void *)CONCAT71(uStack_df,local_e0);
  }
  else {
    if (*(longlong *)(param_1 + 0x88) != 0) {
      uVar1 = FUN_18016e4c0(local_60,&DAT_18020ca24,param_1 + 0x90);
      uVar1 = FUN_18001f730(&local_e0,uVar1,"\" seems to be defined in \"");
      uVar1 = FUN_18016e480(&local_80,uVar1,**(undefined8 **)(param_1 + 0x88));
      uVar1 = FUN_18001f730(&local_c0,uVar1,"\", which is not imported by \"");
      uVar1 = FUN_18016e480(&local_a0,uVar1,param_1 + 0x38);
      local_118 = FUN_18001f730(&local_100,uVar1,
                                "\".  To use it here, please add the necessary import.");
      FUN_180176450(param_1,param_2,param_3,param_4);
      if (0xf < local_e8) {
        operator_delete((void *)CONCAT71(uStack_ff,local_100));
      }
      local_e8 = 0xf;
      local_f0 = 0;
      local_100 = 0;
      if (0xf < local_88) {
        operator_delete((void *)CONCAT71(uStack_9f,local_a0));
      }
      local_88 = 0xf;
      local_90 = 0;
      local_a0 = 0;
      if (0xf < local_a8) {
        operator_delete((void *)CONCAT71(uStack_bf,local_c0));
      }
      local_a8 = 0xf;
      local_b0 = 0;
      local_c0 = 0;
      if (0xf < local_68) {
        operator_delete((void *)CONCAT71(uStack_7f,local_80));
      }
      local_68 = 0xf;
      local_70 = 0;
      local_80 = 0;
      if (0xf < local_c8) {
        operator_delete((void *)CONCAT71(uStack_df,local_e0));
      }
      local_c8 = 0xf;
      local_d0 = 0;
      local_e0 = 0;
      if (0xf < local_48) {
        operator_delete(local_60[0]);
      }
    }
    if (*(longlong *)(param_1 + 0xc0) == 0) {
      return;
    }
    uVar1 = FUN_18016e4c0(local_60,&DAT_18020ca24,param_5);
    uVar1 = FUN_18001f730(&local_100,uVar1,"\" is resolved to \"");
    uVar1 = FUN_18016e480(&local_a0,uVar1,param_1 + 0xb0);
    uVar1 = FUN_18001f730(&local_c0,uVar1,
                          "\", which is not defined. The innermost scope is searched first in name resolution. Consider using a leading \'.\'(i.e., \"."
                         );
    uVar1 = FUN_18016e480(&local_80,uVar1,param_5);
    local_118 = FUN_18001f730(&local_e0,uVar1,"\") to start from the outermost scope.");
    FUN_180176450(param_1,param_2,param_3,param_4);
    if (0xf < local_c8) {
      operator_delete((void *)CONCAT71(uStack_df,local_e0));
    }
    local_c8 = 0xf;
    local_d0 = 0;
    local_e0 = 0;
    if (0xf < local_68) {
      operator_delete((void *)CONCAT71(uStack_7f,local_80));
    }
    local_68 = 0xf;
    local_70 = 0;
    local_80 = 0;
    if (0xf < local_a8) {
      operator_delete((void *)CONCAT71(uStack_bf,local_c0));
    }
    local_a8 = 0xf;
    local_b0 = 0;
    local_c0 = 0;
    if (0xf < local_88) {
      operator_delete((void *)CONCAT71(uStack_9f,local_a0));
    }
    local_88 = 0xf;
    local_90 = 0;
    local_a0 = 0;
    if (0xf < local_e8) {
      operator_delete((void *)CONCAT71(uStack_ff,local_100));
    }
    if (local_48 < 0x10) {
      return;
    }
  }
  local_e8 = 0xf;
  local_f0 = 0;
  local_100 = 0;
  operator_delete(local_60[0]);
  return;
}

