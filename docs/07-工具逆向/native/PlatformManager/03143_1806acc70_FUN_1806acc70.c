
void FUN_1806acc70(longlong param_1,longlong param_2)

{
  longlong lVar1;
  longlong *plVar2;
  longlong lVar3;
  undefined8 uVar4;
  longlong lVar5;
  longlong lVar6;
  
  lVar5 = -1;
  do {
    lVar5 = lVar5 + 1;
  } while (*(char *)(*(longlong *)(param_1 + 0x38) + 0x10 + lVar5) != '\0');
  FUN_1806aba90(param_2 + 0x38);
  *(undefined8 *)(param_2 + 0x10) = *(undefined8 *)(param_1 + 0x10);
  *(undefined8 *)(param_2 + 8) = *(undefined8 *)(param_1 + 8);
  lVar5 = *(longlong *)(param_1 + 0x88);
  if (lVar5 != param_1 + 0x50) {
    do {
      if (lVar5 == 0) break;
      lVar1 = *(longlong *)(lVar5 + 0x28);
      lVar3 = FUN_1806adcb0(param_2 + 0x50,*(longlong *)(lVar5 + 0x20) + 0x10);
      if (lVar3 != 0) {
        lVar6 = -1;
        do {
          lVar6 = lVar6 + 1;
        } while (*(char *)(lVar1 + 0x10 + lVar6) != '\0');
        FUN_1806aba90(lVar3 + 0x28,lVar1 + 0x10);
      }
      lVar5 = *(longlong *)(lVar5 + 0x38);
    } while ((**(longlong **)(lVar5 + 0x28) != 0) || (**(longlong **)(lVar5 + 0x20) != 0));
  }
  for (plVar2 = *(longlong **)(param_1 + 0x28); plVar2 != (longlong *)0x0;
      plVar2 = (longlong *)plVar2[9]) {
    uVar4 = (**(code **)(*plVar2 + 0x78))(plVar2);
    FUN_1806ac560(param_2,uVar4);
  }
  return;
}

