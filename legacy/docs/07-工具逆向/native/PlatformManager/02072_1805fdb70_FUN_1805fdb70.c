
void FUN_1805fdb70(undefined4 *param_1,undefined8 *param_2,undefined8 param_3)

{
  undefined4 *puVar1;
  
  if (*(uint *)(param_2 + 1) < 0xe) {
    *(undefined2 *)((longlong)param_1 + 0xe) = 0x1c05;
    *(char *)((longlong)param_1 + 0xd) = '\r' - *(char *)(param_2 + 1);
    puVar1 = param_1;
  }
  else {
    *(undefined2 *)((longlong)param_1 + 0xe) = 0xc05;
    *param_1 = *(undefined4 *)(param_2 + 1);
    puVar1 = (undefined4 *)FUN_1805fdc00(param_3,*(int *)(param_2 + 1) + 1);
    *(ulonglong *)(param_1 + 2) = *(ulonglong *)(param_1 + 2) & 0xffff000000000000;
    *(ulonglong *)(param_1 + 2) = *(ulonglong *)(param_1 + 2) | (ulonglong)puVar1;
  }
  func_0x000180746604(puVar1,*param_2,*(undefined4 *)(param_2 + 1));
  *(undefined1 *)((ulonglong)*(uint *)(param_2 + 1) + (longlong)puVar1) = 0;
  return;
}

