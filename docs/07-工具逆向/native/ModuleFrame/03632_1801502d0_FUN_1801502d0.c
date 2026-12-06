
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801502d0(undefined8 param_1,undefined8 *param_2,longlong param_3)

{
  undefined2 *puVar1;
  undefined1 auStack_538 [32];
  undefined8 local_518;
  wchar_t *local_508;
  undefined8 **ppuStack_500;
  undefined8 local_4f8;
  undefined8 uStack_4f0;
  undefined4 local_4e8;
  undefined8 local_4e0;
  undefined2 local_4d8;
  undefined2 uStack_4d6;
  undefined4 uStack_4d4;
  undefined4 uStack_4d0;
  undefined4 uStack_4cc;
  undefined8 local_4c8;
  ulonglong local_4c0;
  undefined2 local_4b8;
  undefined6 uStack_4b6;
  undefined8 local_4a8;
  ulonglong local_4a0;
  undefined8 *local_498;
  undefined4 *puStack_490;
  undefined4 local_488;
  undefined4 uStack_484;
  undefined4 uStack_480;
  undefined4 uStack_47c;
  longlong local_478;
  ulonglong uStack_470;
  undefined2 *local_468;
  undefined8 uStack_460;
  undefined8 local_458;
  ulonglong local_450;
  undefined **local_448;
  undefined1 *local_440;
  undefined8 local_438;
  undefined8 local_430;
  undefined1 local_428 [1008];
  ulonglong local_38;
  
  local_4e0 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_538;
  local_4e8 = 0;
  local_438 = 0;
  local_448 = fmt::v5::basic_memory_buffer<wchar_t,500,std::allocator<wchar_t>_>::vftable;
  local_440 = local_428;
  local_430 = 500;
  if (param_3 == 0) {
    local_498 = param_2;
    if (7 < (ulonglong)param_2[3]) {
      local_498 = (undefined8 *)*param_2;
    }
    puStack_490 = (undefined4 *)param_2[2];
    ppuStack_500 = &local_498;
    local_4f8 = (undefined8 *)&DAT_180239990;
    uStack_4f0 = (undefined4 *)0x2;
    local_508 = DAT_1802a66f0;
    local_4d8 = 0x9990;
    uStack_4d6 = 0x8023;
    uStack_4d4 = 1;
    uStack_4d0 = 2;
    uStack_4cc = 0;
    local_518 = 0;
    FUN_180150200(&local_4f8,&local_448,&local_4d8,&local_508);
  }
  else {
    local_4a0 = 7;
    local_4a8 = 0;
    local_4b8 = 0;
    local_4c0 = 7;
    local_4c8 = 0;
    local_4d8 = 0;
    puVar1 = (undefined2 *)FUN_1801496f0(&local_488);
    if (&local_4b8 != puVar1 + 0x10) {
      if (7 < local_4a0) {
        operator_delete((void *)CONCAT62(uStack_4b6,local_4b8));
      }
      local_4a0 = 7;
      local_4a8 = 0;
      local_4b8 = 0;
      FUN_18003ee10(&local_4b8,puVar1 + 0x10);
    }
    if (&local_4d8 != puVar1) {
      if (7 < local_4c0) {
        operator_delete((void *)CONCAT44(uStack_4d4,CONCAT22(uStack_4d6,local_4d8)));
      }
      local_4c0 = 7;
      local_4c8 = 0;
      local_4d8 = 0;
      FUN_18003ee10(&local_4d8,puVar1);
    }
    if (7 < local_450) {
      operator_delete(local_468);
    }
    local_450 = 7;
    local_458 = 0;
    local_468 = (undefined2 *)((ulonglong)local_468 & 0xffffffffffff0000);
    if (7 < uStack_470) {
      operator_delete((void *)CONCAT44(uStack_484,local_488));
    }
    puVar1 = &local_4b8;
    if (7 < local_4a0) {
      puVar1 = (undefined2 *)CONCAT62(uStack_4b6,local_4b8);
    }
    local_4f8._0_4_ = SUB84(puVar1,0);
    local_4f8._4_4_ = (undefined4)((ulonglong)puVar1 >> 0x20);
    uStack_4f0._0_4_ = (undefined4)local_4a8;
    uStack_4f0._4_4_ = (undefined4)((ulonglong)local_4a8 >> 0x20);
    local_468 = &local_4d8;
    if (7 < local_4c0) {
      local_468 = (undefined2 *)CONCAT44(uStack_4d4,CONCAT22(uStack_4d6,local_4d8));
    }
    local_488 = (undefined4)local_4f8;
    uStack_484 = local_4f8._4_4_;
    uStack_480 = (undefined4)uStack_4f0;
    uStack_47c = uStack_4f0._4_4_;
    uStack_470 = (ulonglong)ppuStack_500;
    uStack_460 = local_4c8;
    local_4f8 = DAT_1802a66f8;
    uStack_4f0 = &local_488;
    local_498 = DAT_1802a66f8;
    local_508 = L"{}.{}{}";
    ppuStack_500 = (undefined8 **)0x7;
    local_518 = 0;
    puStack_490 = uStack_4f0;
    local_478 = param_3;
    FUN_180150200(&local_4f8,&local_448,&local_508,&local_498);
    if (7 < local_4c0) {
      operator_delete((void *)CONCAT44(uStack_4d4,CONCAT22(uStack_4d6,local_4d8)));
    }
    local_4c0 = 7;
    local_4c8 = 0;
    local_4d8 = 0;
    if (7 < local_4a0) {
      operator_delete((void *)CONCAT62(uStack_4b6,local_4b8));
    }
  }
  FUN_180150290(param_1,&local_448);
  local_448 = fmt::v5::basic_memory_buffer<wchar_t,500,std::allocator<wchar_t>_>::vftable;
  if (local_440 != local_428) {
    operator_delete(local_440);
  }
  return param_1;
}

