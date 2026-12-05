
void FUN_1801a70f0(longlong param_1,undefined4 param_2)

{
  undefined4 *puVar1;
  bool bVar2;
  undefined4 local_res10 [6];
  
  bVar2 = *(uint *)(param_1 + 0x10) < 4;
  if (bVar2) {
    puVar1 = local_res10;
  }
  else {
    puVar1 = *(undefined4 **)(param_1 + 8);
  }
  *puVar1 = param_2;
  if (!bVar2) {
    *(longlong *)(param_1 + 8) = *(longlong *)(param_1 + 8) + 4;
    *(int *)(param_1 + 0x10) = *(int *)(param_1 + 0x10) + -4;
    return;
  }
  FUN_1801a71c0(param_1,local_res10,4);
  return;
}

