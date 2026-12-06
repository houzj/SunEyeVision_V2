
void FUN_1801ab670(longlong *param_1,ulonglong param_2)

{
  longlong lVar1;
  ulonglong uVar2;
  longlong lVar3;
  undefined8 *puVar4;
  bool bVar5;
  
  lVar1 = param_1[1];
  *param_1 = 0;
  param_1[2] = param_2;
  bVar5 = param_2 < *(ulonglong *)(lVar1 + 8);
  do {
    if (!bVar5) {
      return;
    }
    uVar2 = param_1[2];
    lVar3 = *(longlong *)(lVar1 + 0x20);
    puVar4 = *(undefined8 **)(lVar3 + uVar2 * 8);
    if (puVar4 != (undefined8 *)0x0) {
      if (puVar4 != *(undefined8 **)(lVar3 + (uVar2 ^ 1) * 8)) {
        *param_1 = (longlong)puVar4;
        return;
      }
      if ((puVar4 != (undefined8 *)0x0) && (puVar4 == *(undefined8 **)(lVar3 + (uVar2 ^ 1) * 8))) {
        lVar1 = *(longlong *)*puVar4;
        param_1[3] = lVar1;
        *param_1 = *(longlong *)(lVar1 + 0x20);
        return;
      }
    }
    param_1[2] = uVar2 + 1;
    bVar5 = uVar2 + 1 < *(ulonglong *)(lVar1 + 8);
  } while( true );
}

