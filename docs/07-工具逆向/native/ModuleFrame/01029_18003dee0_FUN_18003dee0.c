
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_18003dee0(undefined8 *param_1,undefined8 param_2)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  undefined1 auStack_348 [32];
  undefined8 *local_328;
  undefined8 local_320;
  undefined2 local_318 [8];
  undefined8 local_308;
  undefined8 local_300;
  undefined2 local_2f8 [8];
  undefined8 local_2e8;
  undefined8 local_2e0;
  undefined8 local_2d8;
  undefined8 *local_2d0;
  undefined2 local_2c8;
  undefined6 uStack_2c6;
  undefined8 local_2b8;
  ulonglong local_2b0;
  undefined2 local_2a8;
  undefined6 uStack_2a6;
  undefined8 local_298;
  ulonglong local_290;
  undefined2 local_288;
  undefined6 uStack_286;
  undefined8 local_278;
  ulonglong local_270;
  void *local_268 [3];
  ulonglong local_250;
  undefined1 local_248;
  undefined7 uStack_247;
  undefined8 local_238;
  ulonglong local_230;
  char local_228;
  char local_227;
  char local_226;
  int local_28;
  ulonglong local_18;
  
  local_2d8 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_348;
  local_320 = param_2;
  local_2d0 = param_1;
  FUN_18003ece0(&local_2c8,param_1,&DAT_18021dc6c);
  local_228 = '\0';
  memset(&local_227,0,0x1ff);
  local_28 = 0;
  local_2e0 = 7;
  local_2e8 = 0;
  local_2f8[0] = 0;
  FUN_18003efa0(local_2f8,&local_2c8,0,0xffffffffffffffff);
  puVar2 = (undefined8 *)FUN_1800dabb0(&local_248,local_2f8,1);
  if (0xf < (ulonglong)puVar2[3]) {
    puVar2 = (undefined8 *)*puVar2;
  }
  local_328 = (undefined8 *)FUN_1800da790(puVar2,&local_228);
  if (0xf < local_230) {
    operator_delete((void *)CONCAT71(uStack_247,local_248));
  }
  local_230 = 0xf;
  local_238 = 0;
  local_248 = 0;
  puVar2 = local_328;
  if (local_328 == (undefined8 *)0x0) {
    if (7 < local_2b0) {
      operator_delete((void *)CONCAT62(uStack_2c6,local_2c8));
    }
    local_2b0 = 7;
    local_2b8 = 0;
    local_2c8 = 0;
    if (7 < (ulonglong)param_1[3]) {
      operator_delete((void *)*param_1);
    }
    param_1[3] = 7;
    param_1[2] = 0;
    *(undefined2 *)param_1 = 0;
    uVar4 = 0xe0000204;
  }
  else {
    do {
      if (((local_228 != DAT_18021dc78) || (local_227 != DAT_18021dc79)) &&
         ((local_228 != DAT_18021dc74 ||
          ((local_227 != DAT_18021dc75 || (local_226 != DAT_18021dc76)))))) {
        if (local_28 == 2) {
          uVar4 = FUN_1800daac0(&local_288,&local_228,DAT_1802a66c4 == 1);
          uVar3 = FUN_18003ece0(&local_2a8,param_1,&DAT_18021dc58);
          FUN_18003e750(local_268,uVar3,uVar4);
          if (7 < local_290) {
            operator_delete((void *)CONCAT62(uStack_2a6,local_2a8));
          }
          local_290 = 7;
          local_298 = 0;
          local_2a8 = 0;
          if (7 < local_270) {
            operator_delete((void *)CONCAT62(uStack_286,local_288));
          }
          local_270 = 7;
          local_278 = 0;
          local_288 = 0;
          local_300 = 7;
          local_308 = 0;
          local_318[0] = 0;
          FUN_18003efa0(local_318,local_268,0,0xffffffffffffffff);
          FUN_18003dee0(local_318,local_320);
        }
        else {
          uVar4 = FUN_1800daac0(&local_2a8,&local_228,DAT_1802a66c4 == 1);
          uVar3 = FUN_18003ece0(&local_288,param_1,&DAT_18021dc58);
          FUN_18003e750(local_268,uVar3,uVar4);
          if (7 < local_270) {
            operator_delete((void *)CONCAT62(uStack_286,local_288));
          }
          local_270 = 7;
          local_278 = 0;
          local_288 = 0;
          if (7 < local_290) {
            operator_delete((void *)CONCAT62(uStack_2a6,local_2a8));
          }
          local_290 = 7;
          local_298 = 0;
          local_2a8 = 0;
          FUN_18003e380(local_320,local_268);
        }
        puVar2 = local_328;
        if (7 < local_250) {
          operator_delete(local_268[0]);
          puVar2 = local_328;
        }
      }
      cVar1 = FUN_1800da950(puVar2,&local_228);
    } while (cVar1 != '\0');
    FindClose((HANDLE)*puVar2);
    operator_delete(puVar2);
    if (7 < local_2b0) {
      operator_delete((void *)CONCAT62(uStack_2c6,local_2c8));
    }
    local_2b0 = 7;
    local_2b8 = 0;
    local_2c8 = 0;
    if (7 < (ulonglong)param_1[3]) {
      operator_delete((void *)*param_1);
    }
    param_1[3] = 7;
    param_1[2] = 0;
    *(undefined2 *)param_1 = 0;
    uVar4 = 0;
  }
  return uVar4;
}

