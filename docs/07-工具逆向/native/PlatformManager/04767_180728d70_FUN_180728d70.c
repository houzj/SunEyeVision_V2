
void FUN_180728d70(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  
  iVar1 = *(int *)(param_1 + 0x94);
  if (iVar1 < *(int *)(param_1 + 0x90)) {
    (**(code **)(**(longlong **)(param_1 + 0x70) + 0x10))
              (*(longlong **)(param_1 + 0x70),*(int *)(param_1 + 0x90) - iVar1,iVar1,param_4,
               0xfffffffffffffffe);
  }
  if (0xf < *(ulonglong *)(param_1 + 0x58)) {
    func_0x000180745cac(*(undefined8 *)(param_1 + 0x40));
  }
  *(undefined8 *)(param_1 + 0x58) = 0xf;
  *(undefined8 *)(param_1 + 0x50) = 0;
  *(undefined1 *)(param_1 + 0x40) = 0;
  if (0xf < *(ulonglong *)(param_1 + 0x20)) {
    func_0x000180745cac(*(undefined8 *)(param_1 + 8));
  }
  *(undefined8 *)(param_1 + 0x20) = 0xf;
  *(undefined8 *)(param_1 + 0x18) = 0;
  *(undefined1 *)(param_1 + 8) = 0;
  return;
}

