
undefined8 * FUN_180155310(longlong param_1,undefined8 *param_2)

{
  undefined8 uVar1;
  undefined8 *puVar2;
  void *local_res8;
  
  puVar2 = (undefined8 *)FUN_180155220(&local_res8,param_1 + 8,param_1 + 0x48,param_1 + 0x28,0);
  uVar1 = *puVar2;
  *puVar2 = 0;
  *param_2 = uVar1;
  if (local_res8 != (void *)0x0) {
    FUN_18015a970((longlong)local_res8 + 0x78);
    if (0xf < *(ulonglong *)((longlong)local_res8 + 0x40)) {
      operator_delete(*(void **)((longlong)local_res8 + 0x28));
    }
    *(undefined8 *)((longlong)local_res8 + 0x40) = 0xf;
    *(undefined8 *)((longlong)local_res8 + 0x38) = 0;
    *(undefined1 *)((longlong)local_res8 + 0x28) = 0;
    if (0xf < *(ulonglong *)((longlong)local_res8 + 0x20)) {
      operator_delete(*(void **)((longlong)local_res8 + 8));
    }
    *(undefined8 *)((longlong)local_res8 + 0x20) = 0xf;
    *(undefined8 *)((longlong)local_res8 + 0x18) = 0;
    *(undefined1 *)((longlong)local_res8 + 8) = 0;
    operator_delete(local_res8);
  }
  return param_2;
}

