
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 * FUN_180148850(undefined8 *param_1,undefined8 param_2,undefined8 *param_3)

{
  undefined8 *puVar1;
  undefined8 **ppuVar2;
  undefined8 **ppuVar3;
  undefined8 *puVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  undefined1 auStack_88 [32];
  undefined8 *local_68;
  undefined4 local_60;
  void *local_58;
  undefined8 local_50;
  undefined8 *local_48;
  undefined8 *local_40;
  ulonglong local_38;
  
  local_50 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  *param_1 = spdlog::pattern_formatter::vftable;
  param_1[4] = 0xf;
  param_1[3] = 0;
  *(undefined1 *)(param_1 + 1) = 0;
  local_48 = param_1;
  local_40 = param_3;
  FUN_180006300(param_1 + 1,&DAT_1802397d0,2);
  param_1[8] = 0xf;
  param_1[7] = 0;
  *(undefined1 *)(param_1 + 5) = 0;
  FUN_18001f540(param_1 + 5,param_3);
  *(undefined4 *)(param_1 + 9) = 0;
  param_1[0xe] = 0;
  param_1[0xf] = 0;
  param_1[0x10] = 0;
  param_1[0x11] = 0;
  *(undefined8 *)((longlong)param_1 + 0x4c) = 0;
  *(undefined8 *)((longlong)param_1 + 0x54) = 0;
  *(undefined8 *)((longlong)param_1 + 0x5c) = 0;
  *(undefined8 *)((longlong)param_1 + 100) = 0;
  *(undefined4 *)((longlong)param_1 + 0x6c) = 0;
  local_68 = (undefined8 *)0x0;
  local_60 = 0;
  puVar6 = (undefined8 *)FUN_1801487c0(&local_58,&local_68);
  puVar1 = (undefined8 *)*puVar6;
  *puVar6 = 0;
  ppuVar2 = (undefined8 **)param_1[0x10];
  puVar6 = puVar1;
  local_68 = puVar1;
  if (&local_68 < ppuVar2) {
    ppuVar3 = (undefined8 **)param_1[0xf];
    if (ppuVar3 <= &local_68) {
      if (ppuVar2 == (undefined8 **)param_1[0x11]) {
        FUN_18015a230(param_1 + 0xf);
      }
      puVar1 = (undefined8 *)(param_1[0xf] + ((longlong)&local_68 - (longlong)ppuVar3 >> 3) * 8);
      puVar4 = (undefined8 *)param_1[0x10];
      if (puVar4 != (undefined8 *)0x0) {
        uVar5 = *puVar1;
        *puVar1 = 0;
        *puVar4 = uVar5;
        puVar6 = local_68;
      }
      goto LAB_1801489b1;
    }
  }
  if (ppuVar2 == (undefined8 **)param_1[0x11]) {
    FUN_18015a230(param_1 + 0xf);
  }
  if ((undefined8 *)param_1[0x10] != (undefined8 *)0x0) {
    puVar6 = (undefined8 *)0x0;
    *(undefined8 *)param_1[0x10] = puVar1;
  }
LAB_1801489b1:
  param_1[0x10] = param_1[0x10] + 8;
  if (puVar6 != (undefined8 *)0x0) {
    (**(code **)*puVar6)(puVar6,1);
  }
  if (local_58 != (void *)0x0) {
    *(undefined ***)((longlong)local_58 + 0x20) =
         fmt::v5::basic_memory_buffer<char,128,std::allocator<char>_>::vftable;
    if (*(void **)((longlong)local_58 + 0x28) != (void *)((longlong)local_58 + 0x40)) {
      operator_delete(*(void **)((longlong)local_58 + 0x28));
    }
    *(undefined ***)((longlong)local_58 + 0x20) = fmt::v5::internal::basic_buffer<char>::vftable;
    operator_delete(local_58);
  }
  if (0xf < (ulonglong)param_3[3]) {
    operator_delete((void *)*param_3);
  }
  param_3[3] = 0xf;
  param_3[2] = 0;
  *(undefined1 *)param_3 = 0;
  return param_1;
}

