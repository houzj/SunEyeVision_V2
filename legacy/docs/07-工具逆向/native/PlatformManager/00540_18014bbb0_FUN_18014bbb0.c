
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18014bbb0(longlong param_1)

{
  longlong lVar1;
  undefined8 uVar2;
  undefined8 uStack_18;
  undefined8 uStack_10;
  
  lVar1 = *(longlong *)(param_1 + 8);
  uVar2 = *(undefined8 *)(param_1 + 0x10);
  if (((*(uint *)(lVar1 + 0x38) & 0x20000) == 0) || (*(int *)(lVar1 + 0x88) == 0x103)) {
    CloseHandle(*(undefined8 *)(lVar1 + 0xe0));
    *(undefined8 *)(lVar1 + 0xe0) = 0xffffffffffffffff;
    func_0x00018014d458(lVar1);
    uStack_18 = _UNK_1807c48b8;
    uStack_10 = _UNK_1807c48c0;
    FUN_18014ba90(uVar2,lVar1,&uStack_18);
  }
  return;
}

