
undefined8 FUN_1805c2bf0(undefined8 param_1,longlong param_2,undefined8 param_3)

{
  longlong *plVar1;
  longlong lVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  longlong lVar6;
  char *pcVar7;
  
  if (param_2 == 0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807d1b98,&UNK_1807d1bc8,0x7d);
    }
    return 0xe0000001;
  }
  lVar6 = FUN_1806ac6c0(param_2,&UNK_1807d1b80);
  if (lVar6 == 0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807d1b50,&UNK_1807d1bc8,0x84);
    }
    return 0xe0000207;
  }
  plVar1 = *(longlong **)(lVar6 + 0x28);
  do {
    if (plVar1 == (longlong *)0x0) {
code_r0x0001805c2cb8:
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar5 = FUN_18057a310();
        FUN_18057a4b0(uVar5,4,&UNK_1807d1c50,&UNK_1807d1bc8,0x8b);
      }
      return 0xe0000207;
    }
    lVar6 = (**(code **)(*plVar1 + 0x30))(plVar1);
    if (lVar6 != 0) {
      lVar6 = (**(code **)(*plVar1 + 0x30))(plVar1);
      if (lVar6 != 0) {
        lVar2 = *(longlong *)(lVar6 + 0x88);
        break;
      }
      goto code_r0x0001805c2cb8;
    }
    plVar1 = (longlong *)plVar1[9];
  } while( true );
joined_r0x0001805c2d28:
  if (lVar2 == lVar6 + 0x50) {
code_r0x0001805c2d4d:
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807d1c08,&UNK_1807d1bc8,0x92,&UNK_1807d1c40);
    }
    return 0xe0000208;
  }
  iVar4 = func_0x0001807466d6(*(longlong *)(lVar2 + 0x20) + 0x10,&UNK_1807d1c40);
  if (iVar4 == 0) {
    pcVar7 = (char *)(*(longlong *)(lVar2 + 0x28) + 0x10);
    if (pcVar7 != (char *)0x0) {
      if (*pcVar7 == '\0') {
        FUN_180577de0(param_3,pcVar7,0);
        return 0;
      }
      lVar6 = -1;
      do {
        lVar6 = lVar6 + 1;
      } while (pcVar7[lVar6] != '\0');
      FUN_180577de0(param_3);
      return 0;
    }
    goto code_r0x0001805c2d4d;
  }
  lVar2 = *(longlong *)(lVar2 + 0x38);
  goto joined_r0x0001805c2d28;
}

