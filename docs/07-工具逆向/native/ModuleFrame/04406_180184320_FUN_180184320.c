
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

bool FUN_180184320(int param_1,undefined8 param_2,undefined8 param_3)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  char cVar3;
  undefined8 *puVar4;
  ulonglong uVar5;
  int iVar6;
  undefined1 auStack_2c8 [32];
  undefined8 *local_2a8;
  undefined8 *local_2a0;
  undefined8 *local_298;
  undefined8 *local_290;
  undefined8 *local_288;
  undefined8 *local_280;
  undefined8 *local_278;
  undefined8 *local_270;
  undefined8 *local_268;
  undefined8 *puStack_260;
  undefined8 local_258;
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
  undefined1 *local_78;
  undefined4 local_70;
  ulonglong local_48;
  
  local_250 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_2c8;
  local_230 = 0xf;
  iVar6 = 0;
  local_238 = 0;
  local_248 = 0;
  FUN_18003b590(&local_248,(longlong)(param_1 * 2),0x20);
  local_268 = (undefined8 *)0x0;
  puStack_260 = (undefined8 *)0x0;
  local_258 = 0;
  cVar3 = FUN_180187cd0(param_1,param_2,&local_268);
  puVar2 = puStack_260;
  puVar1 = local_268;
  if ((cVar3 != '\0') &&
     (uVar5 = (longlong)puStack_260 - (longlong)local_268 >> 5, puVar4 = local_268, uVar5 != 0)) {
    do {
      local_d8 = puVar4;
      if (0xf < (ulonglong)puVar4[3]) {
        local_d8 = (undefined8 *)*puVar4;
      }
      local_d0 = (undefined4)puVar4[2];
      local_78 = &local_248;
      if (0xf < local_230) {
        local_78 = (undefined1 *)CONCAT71(uStack_247,local_248);
      }
      local_70 = (undefined4)local_238;
      local_168 = 0;
      local_160 = 0xffffffff;
      local_1c8 = 0;
      local_1c0 = 0xffffffff;
      local_108 = 0;
      local_100 = 0xffffffff;
      local_228 = 0;
      local_220 = 0xffffffff;
      local_a8 = 0;
      local_a0 = 0xffffffff;
      local_1f8 = 0;
      local_1f0 = 0xffffffff;
      local_198 = 0;
      local_190 = 0xffffffff;
      local_138 = 0;
      local_130 = 0xffffffff;
      local_270 = &local_168;
      local_280 = &local_108;
      local_288 = &local_228;
      local_290 = &local_a8;
      local_298 = &local_1f8;
      local_2a0 = &local_198;
      local_2a8 = &local_138;
      local_278 = &local_1c8;
      FUN_1801d9bd0(param_3,"$0option $1;\n",&local_78,&local_d8);
      iVar6 = iVar6 + 1;
      puVar4 = puVar4 + 4;
    } while ((ulonglong)(longlong)iVar6 < uVar5);
  }
  puVar4 = puVar1;
  if (puVar1 != (undefined8 *)0x0) {
    for (; puVar4 != puVar2; puVar4 = puVar4 + 4) {
      if (0xf < (ulonglong)puVar4[3]) {
        operator_delete((void *)*puVar4);
      }
      puVar4[3] = 0xf;
      puVar4[2] = 0;
      *(undefined1 *)puVar4 = 0;
    }
    operator_delete(puVar1);
  }
  if (0xf < local_230) {
    operator_delete((void *)CONCAT71(uStack_247,local_248));
  }
  return puVar1 != puVar2;
}

