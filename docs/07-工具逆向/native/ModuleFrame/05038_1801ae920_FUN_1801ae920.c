
undefined4 FUN_1801ae920(longlong *param_1)

{
  longlong lVar1;
  
  lVar1 = (**(code **)(*param_1 + 0x78))();
  if (*(char *)(lVar1 + 0xc) != '\0') {
    return (*(undefined4 **)(lVar1 + 0x10))[2];
  }
  return **(undefined4 **)(lVar1 + 0x10);
}

