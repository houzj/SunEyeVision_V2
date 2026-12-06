
longlong FUN_18014cf50(longlong *param_1,longlong param_2)

{
  longlong lVar1;
  longlong lVar2;
  longlong lVar3;
  longlong lVar4;
  int iVar5;
  
  lVar4 = *(longlong *)(param_2 + 0x50);
  if (lVar4 == 0) {
    lVar4 = *(longlong *)(param_2 + 0x58);
  }
  else {
    lVar3 = *(longlong *)(param_2 + 0x58);
    if (lVar3 != 0) {
      lVar4 = *(longlong *)(lVar3 + 0x50);
      while (lVar2 = lVar4, lVar2 != 0) {
        lVar3 = lVar2;
        lVar4 = *(longlong *)(lVar2 + 0x50);
      }
      lVar4 = *(longlong *)(lVar3 + 0x58);
      lVar2 = *(longlong *)(lVar3 + 0x60);
      iVar5 = *(int *)(lVar3 + 0x68);
      if (lVar4 != 0) {
        *(longlong *)(lVar4 + 0x60) = lVar2;
      }
      if (lVar2 == 0) {
        *param_1 = lVar4;
      }
      else if (*(longlong *)(lVar2 + 0x50) == lVar3) {
        *(longlong *)(lVar2 + 0x50) = lVar4;
      }
      else {
        *(longlong *)(lVar2 + 0x58) = lVar4;
      }
      if (*(longlong *)(lVar3 + 0x60) == param_2) {
        lVar2 = lVar3;
      }
      func_0x000180746604(lVar3 + 0x50,param_2 + 0x50,0x20);
      lVar1 = *(longlong *)(param_2 + 0x60);
      if (lVar1 == 0) {
        *param_1 = lVar3;
      }
      else if (*(longlong *)(lVar1 + 0x50) == param_2) {
        *(longlong *)(lVar1 + 0x50) = lVar3;
      }
      else {
        *(longlong *)(lVar1 + 0x58) = lVar3;
      }
      *(longlong *)(*(longlong *)(param_2 + 0x50) + 0x60) = lVar3;
      lVar1 = lVar2;
      if (*(longlong *)(param_2 + 0x58) != 0) {
        *(longlong *)(*(longlong *)(param_2 + 0x58) + 0x60) = lVar3;
      }
      for (; lVar1 != 0; lVar1 = *(longlong *)(lVar1 + 0x60)) {
      }
      goto code_r0x00018014d062;
    }
  }
  lVar2 = *(longlong *)(param_2 + 0x60);
  iVar5 = *(int *)(param_2 + 0x68);
  if (lVar4 != 0) {
    *(longlong *)(lVar4 + 0x60) = lVar2;
  }
  if (lVar2 == 0) {
    *param_1 = lVar4;
  }
  else if (*(longlong *)(lVar2 + 0x50) == param_2) {
    *(longlong *)(lVar2 + 0x50) = lVar4;
  }
  else {
    *(longlong *)(lVar2 + 0x58) = lVar4;
  }
code_r0x00018014d062:
  if (iVar5 == 0) {
    func_0x00018014cc60(param_1,lVar2,lVar4);
  }
  return param_2;
}

