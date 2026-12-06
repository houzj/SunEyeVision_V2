
longlong FUN_1806d56d0(longlong param_1,longlong *param_2,undefined8 param_3)

{
  longlong lVar1;
  longlong *plVar2;
  longlong lVar3;
  longlong lVar4;
  int aiStack_28 [2];
  longlong lStack_20;
  undefined1 auStack_18 [16];
  
  if (*(longlong *)**(undefined8 **)(param_1 + 8) != 0) {
    func_0x000180149b20();
  }
  plVar2 = (longlong *)(**(code **)(*param_2 + 0xb0))(param_2,auStack_18);
  lVar1 = *plVar2;
  lVar4 = 0;
  FUN_1806d9440(*(undefined8 *)(param_1 + 8),aiStack_28,param_3,*(undefined8 *)(lVar1 + 8),0);
  if (aiStack_28[0] == 2) {
    if (*(char *)(lStack_20 + 0x44) != '\0') {
      return lStack_20;
    }
  }
  else if (((aiStack_28[0] == 1) && (*(char *)(*(longlong *)(lVar1 + 0x20) + 0x48) != '\0')) &&
          (0 < *(int *)(lStack_20 + 0x78))) {
    lVar3 = *(longlong *)(lStack_20 + 0x80);
    do {
      if (((*(longlong *)(lVar3 + 0x50) == lVar1) && (*(int *)(lVar3 + 0x3c) == 0xb)) &&
         ((*(int *)(lVar3 + 0x40) == 1 && (*(longlong *)(lVar3 + 0x68) == lStack_20)))) {
        return lVar3;
      }
      lVar4 = lVar4 + 1;
      lVar3 = lVar3 + 0x90;
    } while (lVar4 < *(int *)(lStack_20 + 0x78));
  }
  return 0;
}

