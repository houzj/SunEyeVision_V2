
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined1 * FUN_180181b20(longlong param_1,undefined1 *param_2,undefined8 param_3)

{
  longlong *plVar1;
  undefined4 uVar2;
  undefined1 auStack_278 [32];
  undefined8 *local_258;
  undefined8 *local_250;
  undefined8 *local_248;
  undefined8 *local_240;
  undefined8 *local_238;
  undefined8 *local_230;
  undefined8 *local_228;
  undefined8 *local_220;
  undefined4 local_218;
  undefined8 local_210;
  undefined1 *local_208;
  undefined8 local_200;
  undefined4 local_1f8;
  undefined8 local_1d0;
  undefined4 local_1c8;
  undefined8 local_1a0;
  undefined4 local_198;
  undefined8 local_170;
  undefined4 local_168;
  undefined8 local_140;
  undefined4 local_138;
  undefined8 local_110;
  undefined4 local_108;
  undefined8 local_e0;
  undefined4 local_d8;
  undefined8 local_b0;
  undefined4 local_a8;
  undefined8 local_80;
  undefined4 local_78;
  longlong local_50;
  undefined4 local_48;
  ulonglong local_20;
  
  local_210 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_278;
  uVar2 = 0;
  *(undefined8 *)(param_2 + 0x18) = 0xf;
  *(undefined8 *)(param_2 + 0x10) = 0;
  *param_2 = 0;
  local_218 = 1;
  local_208 = param_2;
  if (*(char *)(param_1 + 0x44) != '\0') {
    plVar1 = *(longlong **)(*(longlong *)(param_1 + 0x50) + 8);
    local_50 = (longlong)plVar1;
    if (0xf < (ulonglong)plVar1[3]) {
      local_50 = *plVar1;
    }
    local_48 = (undefined4)plVar1[2];
    local_140 = 0;
    local_138 = 0xffffffff;
    local_1a0 = 0;
    local_198 = 0xffffffff;
    local_e0 = 0;
    local_d8 = 0xffffffff;
    local_200 = 0;
    local_1f8 = 0xffffffff;
    local_80 = 0;
    local_78 = 0xffffffff;
    local_1d0 = 0;
    local_1c8 = 0xffffffff;
    local_170 = 0;
    local_168 = 0xffffffff;
    local_110 = 0;
    local_108 = 0xffffffff;
    local_b0 = 0;
    local_a8 = 0xffffffff;
    local_220 = &local_140;
    local_228 = &local_1a0;
    local_230 = &local_e0;
    local_238 = &local_200;
    local_240 = &local_80;
    local_248 = &local_1d0;
    local_250 = &local_170;
    local_258 = &local_110;
    FUN_1801d9bd0(param_2,"extend .$0 {\n",&local_50,&local_b0);
    uVar2 = 1;
  }
  local_258 = (undefined8 *)param_3;
  FUN_180180d30(param_1,uVar2,0,param_2);
  if (*(char *)(param_1 + 0x44) != '\0') {
    FUN_18001f5e0(param_2,&DAT_18020cb58,2);
  }
  return param_2;
}

