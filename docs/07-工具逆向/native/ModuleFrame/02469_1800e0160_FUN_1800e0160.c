
void FUN_1800e0160(longlong param_1)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  longlong lVar3;
  
  puVar1 = *(undefined8 **)(param_1 + 0x118);
  for (puVar2 = (undefined8 *)*puVar1; puVar2 != puVar1; puVar2 = (undefined8 *)*puVar2) {
    lVar3 = puVar2[2];
    if (lVar3 != 0) {
      FUN_1801e5810(lVar3 + 0x18);
      FUN_180020080(lVar3 + 8,*(undefined8 *)(*(longlong *)(lVar3 + 8) + 8));
      *(longlong *)(*(longlong *)(lVar3 + 8) + 8) = *(longlong *)(lVar3 + 8);
      *(undefined8 *)*(undefined8 *)(lVar3 + 8) = *(undefined8 *)(lVar3 + 8);
      *(longlong *)(*(longlong *)(lVar3 + 8) + 0x10) = *(longlong *)(lVar3 + 8);
      *(undefined8 *)(lVar3 + 0x10) = 0;
      FUN_1801e5770(lVar3 + 0x18);
    }
  }
  FUN_1801e5810(param_1 + 0x48);
  FUN_180020080(param_1 + 0x38,*(undefined8 *)(*(longlong *)(param_1 + 0x38) + 8));
  *(longlong *)(*(longlong *)(param_1 + 0x38) + 8) = *(longlong *)(param_1 + 0x38);
  *(undefined8 *)*(undefined8 *)(param_1 + 0x38) = *(undefined8 *)(param_1 + 0x38);
  *(longlong *)(*(longlong *)(param_1 + 0x38) + 0x10) = *(longlong *)(param_1 + 0x38);
  *(undefined8 *)(param_1 + 0x40) = 0;
  FUN_1801e5770(param_1 + 0x48);
  return;
}

