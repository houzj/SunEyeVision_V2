
void FUN_180149050(longlong *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 local_res8 [2];
  void *local_res18 [2];
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  puVar1 = (undefined8 *)FUN_180148f70(local_res18);
  local_res8[0] = *puVar1;
  *puVar1 = 0;
  (**(code **)(*param_1 + 0x40))(param_1,local_res8,param_3,param_4,uVar2);
  if (local_res18[0] != (void *)0x0) {
    FUN_18015a970((longlong)local_res18[0] + 0x78);
    if (0xf < *(ulonglong *)((longlong)local_res18[0] + 0x40)) {
      operator_delete(*(void **)((longlong)local_res18[0] + 0x28));
    }
    *(undefined8 *)((longlong)local_res18[0] + 0x40) = 0xf;
    *(undefined8 *)((longlong)local_res18[0] + 0x38) = 0;
    *(undefined1 *)((longlong)local_res18[0] + 0x28) = 0;
    if (0xf < *(ulonglong *)((longlong)local_res18[0] + 0x20)) {
      operator_delete(*(void **)((longlong)local_res18[0] + 8));
    }
    *(undefined8 *)((longlong)local_res18[0] + 0x20) = 0xf;
    *(undefined8 *)((longlong)local_res18[0] + 0x18) = 0;
    *(undefined1 *)((longlong)local_res18[0] + 8) = 0;
    operator_delete(local_res18[0]);
  }
  return;
}

