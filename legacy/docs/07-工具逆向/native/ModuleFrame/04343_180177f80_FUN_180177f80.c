
undefined1 * FUN_180177f80(longlong param_1,undefined8 param_2)

{
  undefined1 **ppuVar1;
  undefined1 **ppuVar2;
  undefined1 *puVar3;
  ulonglong *puVar4;
  undefined1 *local_res8;
  undefined8 uVar5;
  
  uVar5 = 0xfffffffffffffffe;
  puVar3 = operator_new(0x20);
  if (puVar3 == (undefined1 *)0x0) {
    puVar3 = (undefined1 *)0x0;
  }
  else {
    *(undefined8 *)(puVar3 + 0x18) = 0xf;
    *(undefined8 *)(puVar3 + 0x10) = 0;
    *puVar3 = 0;
    local_res8 = puVar3;
    FUN_180006470(puVar3,param_2,0,0xffffffffffffffff,uVar5);
  }
  puVar4 = (ulonglong *)(param_1 + 0xd8);
  ppuVar1 = *(undefined1 ***)(param_1 + 0xe0);
  local_res8 = puVar3;
  if ((&local_res8 < ppuVar1) && (ppuVar2 = (undefined1 **)*puVar4, ppuVar2 <= &local_res8)) {
    if (ppuVar1 == *(undefined1 ***)(param_1 + 0xe8)) {
      FUN_18018fac0(puVar4,1);
    }
    if (*(undefined8 **)(param_1 + 0xe0) != (undefined8 *)0x0) {
      **(undefined8 **)(param_1 + 0xe0) =
           *(undefined8 *)(*puVar4 + ((longlong)&local_res8 - (longlong)ppuVar2 >> 3) * 8);
    }
  }
  else {
    if (ppuVar1 == *(undefined1 ***)(param_1 + 0xe8)) {
      FUN_18018fac0(puVar4,1);
    }
    if (*(undefined8 **)(param_1 + 0xe0) != (undefined8 *)0x0) {
      **(undefined8 **)(param_1 + 0xe0) = puVar3;
    }
  }
  *(longlong *)(param_1 + 0xe0) = *(longlong *)(param_1 + 0xe0) + 8;
  return puVar3;
}

