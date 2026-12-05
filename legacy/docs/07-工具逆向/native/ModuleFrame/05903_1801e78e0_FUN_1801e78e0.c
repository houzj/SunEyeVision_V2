
void FUN_1801e78e0(longlong *param_1,undefined8 param_2)

{
  longlong lVar1;
  longlong lVar2;
  longlong lVar3;
  
  lVar1 = *param_1;
  lVar2 = *(longlong *)(lVar1 + 0x28);
  lVar3 = *(longlong *)(lVar1 + 0x10);
  *(undefined8 *)(lVar1 + 0x10) = param_2;
  if (*(longlong *)(lVar2 + 0x18) != 0) {
    *(undefined8 *)(*(longlong *)(lVar2 + 0x18) + 0x10) = *(undefined8 *)(lVar2 + 0x10);
  }
  if (*(longlong *)(lVar2 + 0x10) != 0) {
    *(undefined8 *)(*(longlong *)(lVar2 + 0x10) + 0x18) = *(undefined8 *)(lVar2 + 0x18);
  }
  if (*(longlong *)(lVar3 + 0x178) == lVar2) {
    *(undefined8 *)(lVar3 + 0x178) = *(undefined8 *)(lVar2 + 0x18);
  }
  return;
}

