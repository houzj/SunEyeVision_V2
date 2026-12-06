
void FUN_1806acf00(longlong param_1,longlong param_2)

{
  longlong *plVar1;
  undefined8 uVar2;
  longlong lVar3;
  
  lVar3 = -1;
  do {
    lVar3 = lVar3 + 1;
  } while (*(char *)(*(longlong *)(param_1 + 0x38) + 0x10 + lVar3) != '\0');
  FUN_1806aba90(param_2 + 0x38);
  *(undefined8 *)(param_2 + 0x10) = *(undefined8 *)(param_1 + 0x10);
  *(undefined8 *)(param_2 + 8) = *(undefined8 *)(param_1 + 8);
  *(undefined1 *)(param_2 + 0x50) = *(undefined1 *)(param_1 + 0x50);
  *(undefined4 *)(param_2 + 0x54) = *(undefined4 *)(param_1 + 0x54);
  FUN_1806aba90(param_2 + 0x58,*(undefined8 **)(param_1 + 0x58) + 2,
                **(undefined8 **)(param_1 + 0x58));
  *(undefined4 *)(param_2 + 0x60) = *(undefined4 *)(param_1 + 0x60);
  *(undefined8 *)(param_2 + 100) = *(undefined8 *)(param_1 + 100);
  *(undefined1 *)(param_2 + 0x6c) = *(undefined1 *)(param_1 + 0x6c);
  for (plVar1 = *(longlong **)(param_1 + 0x28); plVar1 != (longlong *)0x0;
      plVar1 = (longlong *)plVar1[9]) {
    uVar2 = (**(code **)(*plVar1 + 0x78))(plVar1);
    FUN_1806ac560(param_2,uVar2);
  }
  return;
}

