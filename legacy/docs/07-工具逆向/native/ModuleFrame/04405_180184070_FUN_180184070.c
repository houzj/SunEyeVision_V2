
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined1 * FUN_180184070(longlong param_1,undefined1 *param_2,undefined8 param_3)

{
  undefined8 *puVar1;
  uint uVar2;
  ulonglong uVar4;
  undefined1 auStack_2d8 [32];
  undefined8 *local_2b8;
  undefined8 *local_2b0;
  undefined8 *local_2a8;
  undefined8 *local_2a0;
  undefined8 *local_298;
  undefined8 *local_290;
  undefined8 *local_288;
  undefined8 *local_280;
  undefined4 local_278;
  undefined8 *local_270;
  undefined8 *puStack_268;
  undefined8 local_260;
  undefined1 *local_258;
  undefined8 local_250;
  undefined1 local_248;
  undefined7 uStack_247;
  undefined8 local_238;
  ulonglong local_230;
  undefined8 local_228;
  undefined4 local_220;
  undefined8 local_1f8;
  undefined4 local_1f0;
  undefined8 local_1c8;
  undefined4 local_1c0;
  undefined8 local_198;
  undefined4 local_190;
  undefined8 local_168;
  undefined4 local_160;
  undefined8 local_138;
  undefined4 local_130;
  undefined8 local_108;
  undefined4 local_100;
  undefined8 *local_d8;
  undefined4 local_d0;
  undefined8 local_a8;
  undefined4 local_a0;
  longlong local_78;
  undefined4 local_70;
  ulonglong local_48;
  ulonglong uVar3;
  
  local_250 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_2d8;
  uVar3 = 0;
  local_278 = 0;
  local_230 = 0xf;
  local_238 = 0;
  local_248 = 0;
  local_258 = param_2;
  FUN_180006470(&local_248,param_3,0,0xffffffffffffffff);
  FUN_1801b0060(&local_248);
  FUN_180189e30(&local_270,&local_248,&DAT_180229030,1);
  *(undefined8 *)(param_2 + 0x18) = 0xf;
  *(undefined8 *)(param_2 + 0x10) = 0;
  *param_2 = 0;
  local_278 = 1;
  uVar4 = uVar3;
  if ((longlong)puStack_268 - (longlong)local_270 >> 5 != 0) {
    do {
      puVar1 = (undefined8 *)(uVar4 + (longlong)local_270);
      local_d8 = puVar1;
      if (0xf < (ulonglong)puVar1[3]) {
        local_d8 = (undefined8 *)*puVar1;
      }
      local_d0 = (undefined4)puVar1[2];
      if (*(ulonglong *)(param_1 + 0x90) < 0x10) {
        local_78 = param_1 + 0x78;
      }
      else {
        local_78 = *(longlong *)(param_1 + 0x78);
      }
      local_70 = (undefined4)*(undefined8 *)(param_1 + 0x88);
      local_108 = 0;
      local_100 = 0xffffffff;
      local_1c8 = 0;
      local_1c0 = 0xffffffff;
      local_228 = 0;
      local_220 = 0xffffffff;
      local_168 = 0;
      local_160 = 0xffffffff;
      local_a8 = 0;
      local_a0 = 0xffffffff;
      local_1f8 = 0;
      local_1f0 = 0xffffffff;
      local_198 = 0;
      local_190 = 0xffffffff;
      local_138 = 0;
      local_130 = 0xffffffff;
      local_280 = &local_108;
      local_288 = &local_1c8;
      local_290 = &local_228;
      local_298 = &local_168;
      local_2a0 = &local_a8;
      local_2a8 = &local_1f8;
      local_2b0 = &local_198;
      local_2b8 = &local_138;
      FUN_1801d9bd0(param_2,"$0// $1\n",&local_78,&local_d8);
      uVar2 = (int)uVar3 + 1;
      uVar3 = (ulonglong)uVar2;
      uVar4 = uVar4 + 0x20;
    } while ((ulonglong)(longlong)(int)uVar2 <
             (ulonglong)((longlong)puStack_268 - (longlong)local_270 >> 5));
  }
  puVar1 = local_270;
  if (local_270 != (undefined8 *)0x0) {
    for (; puVar1 != puStack_268; puVar1 = puVar1 + 4) {
      if (0xf < (ulonglong)puVar1[3]) {
        operator_delete((void *)*puVar1);
      }
      puVar1[3] = 0xf;
      puVar1[2] = 0;
      *(undefined1 *)puVar1 = 0;
    }
    operator_delete(local_270);
    local_270 = (undefined8 *)0x0;
    puStack_268 = (undefined8 *)0x0;
    local_260 = 0;
  }
  if (0xf < local_230) {
    operator_delete((void *)CONCAT71(uStack_247,local_248));
  }
  return param_2;
}

