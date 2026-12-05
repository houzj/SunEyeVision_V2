
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18018b180(undefined8 param_1,longlong param_2,longlong param_3)

{
  longlong lVar1;
  longlong lVar2;
  int iVar3;
  longlong lVar4;
  undefined1 auStack_2b8 [32];
  undefined8 *local_298;
  undefined8 *local_290;
  undefined8 *local_288;
  undefined8 *local_280;
  undefined8 *local_278;
  undefined8 *local_270;
  undefined8 *local_268;
  undefined8 *local_260;
  longlong local_258;
  int local_250;
  longlong local_248;
  longlong local_240;
  longlong local_238;
  undefined8 local_230;
  void *local_228 [3];
  ulonglong local_210;
  longlong local_208;
  undefined4 local_200;
  undefined1 local_1fc [36];
  undefined8 local_1d8;
  undefined4 local_1d0;
  undefined8 local_1a8;
  undefined4 local_1a0;
  undefined8 local_178;
  undefined4 local_170;
  undefined8 local_148;
  undefined4 local_140;
  undefined8 local_118;
  undefined4 local_110;
  undefined8 local_e8;
  undefined4 local_e0;
  undefined8 local_b8;
  undefined4 local_b0;
  undefined8 local_88;
  undefined4 local_80;
  undefined8 local_58;
  undefined4 local_50;
  ulonglong local_28;
  
  local_230 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_2b8;
  local_250 = 0;
  iVar3 = 0;
  local_248 = param_3;
  if (0 < *(int *)(param_2 + 0x2c)) {
    local_258 = 0;
    do {
      FUN_18018a9e0(param_1,(longlong)iVar3 * 0x90 + *(longlong *)(param_2 + 0x30),
                    *(undefined8 *)(*(longlong *)(local_248 + 0x30) + 8 + local_258));
      iVar3 = iVar3 + 1;
      local_258 = local_258 + 8;
    } while (iVar3 < *(int *)(param_2 + 0x2c));
  }
  iVar3 = 0;
  if (0 < *(int *)(param_2 + 0x48)) {
    local_258 = 0;
    do {
      FUN_18018b180(param_1,(longlong)iVar3 * 0xa8 + *(longlong *)(param_2 + 0x50),
                    *(undefined8 *)(*(longlong *)(local_248 + 0x60) + 8 + local_258));
      iVar3 = iVar3 + 1;
      local_258 = local_258 + 8;
    } while (iVar3 < *(int *)(param_2 + 0x48));
  }
  iVar3 = 0;
  if (0 < *(int *)(param_2 + 0x58)) {
    local_258 = 0;
    do {
      FUN_18018a5d0(param_1,(longlong)iVar3 * 0x38 + *(longlong *)(param_2 + 0x60),
                    *(undefined8 *)(*(longlong *)(local_248 + 0x78) + 8 + local_258));
      iVar3 = iVar3 + 1;
      local_258 = local_258 + 8;
    } while (iVar3 < *(int *)(param_2 + 0x58));
  }
  iVar3 = 0;
  if (0 < *(int *)(param_2 + 0x78)) {
    local_258 = 0;
    do {
      FUN_18018a9e0(param_1,(longlong)iVar3 * 0x90 + *(longlong *)(param_2 + 0x80),
                    *(undefined8 *)(*(longlong *)(local_248 + 0x48) + 8 + local_258));
      iVar3 = iVar3 + 1;
      local_258 = local_258 + 8;
    } while (iVar3 < *(int *)(param_2 + 0x78));
  }
  lVar1 = local_248;
  lVar4 = 0x1fffffff;
  if (*(char *)(*(longlong *)(param_2 + 0x20) + 0x48) != '\0') {
    lVar4 = 0x7fffffff;
  }
  local_250 = 0;
  if (0 < *(int *)(param_2 + 0x68)) {
    lVar2 = lVar4 + 1;
    local_258 = 0;
    local_240 = lVar4;
    local_238 = lVar2;
    do {
      if (lVar2 < *(int *)(*(longlong *)(param_2 + 0x70) + 4 + local_258)) {
        local_208 = FUN_1801af640(lVar4,local_1fc);
        lVar4 = -1;
        do {
          lVar4 = lVar4 + 1;
        } while (*(char *)(local_208 + lVar4) != '\0');
        local_200 = (undefined4)lVar4;
        local_1d8 = 0;
        local_1d0 = 0xffffffff;
        local_e8 = 0;
        local_e0 = 0xffffffff;
        local_148 = 0;
        local_140 = 0xffffffff;
        local_88 = 0;
        local_80 = 0xffffffff;
        local_1a8 = 0;
        local_1a0 = 0xffffffff;
        local_178 = 0;
        local_170 = 0xffffffff;
        local_118 = 0;
        local_110 = 0xffffffff;
        local_b8 = 0;
        local_b0 = 0xffffffff;
        local_58 = 0;
        local_50 = 0xffffffff;
        local_260 = &local_1d8;
        local_268 = &local_e8;
        local_270 = &local_148;
        local_278 = &local_88;
        local_280 = &local_1a8;
        local_288 = &local_178;
        local_290 = &local_118;
        local_298 = &local_b8;
        local_298 = (undefined8 *)
                    FUN_1801d9b20(local_228,"Extension numbers cannot be greater than $0.",
                                  &local_208,&local_58);
        FUN_180176450(param_1,*(undefined8 *)(param_2 + 8),
                      *(undefined8 *)(*(longlong *)(lVar1 + 0x90) + 8 + local_258),1);
        lVar2 = local_238;
        lVar4 = local_240;
        if (0xf < local_210) {
          operator_delete(local_228[0]);
          lVar2 = local_238;
          lVar4 = local_240;
        }
      }
      local_250 = local_250 + 1;
      local_258 = local_258 + 8;
    } while (local_250 < *(int *)(param_2 + 0x68));
  }
  return;
}

