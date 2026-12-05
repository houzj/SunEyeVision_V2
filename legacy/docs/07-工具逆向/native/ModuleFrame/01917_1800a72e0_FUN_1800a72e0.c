
void FUN_1800a72e0(longlong param_1)

{
  char cVar1;
  undefined8 uVar2;
  
  cVar1 = FUN_18001dbc0(1);
  if (cVar1 != '\0') {
    uVar2 = FUN_18001db50();
    FUN_180015b40(uVar2,1,"[%s@%d] [Group %d] Release group io memory","CGroupNode::ReleaseSolMem",
                  0x54d,*(undefined4 *)(param_1 + 0x2c));
  }
  if (*(void **)(param_1 + 400) != (void *)0x0) {
    operator_delete__(*(void **)(param_1 + 400));
  }
  if (*(void **)(param_1 + 0x198) != (void *)0x0) {
    operator_delete__(*(void **)(param_1 + 0x198));
  }
  *(undefined8 *)(param_1 + 0x198) = 0;
  *(undefined8 *)(param_1 + 400) = 0;
  return;
}

