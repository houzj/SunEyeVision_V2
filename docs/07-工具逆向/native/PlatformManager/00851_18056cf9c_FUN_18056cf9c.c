
undefined8 FUN_18056cf9c(undefined8 param_1)

{
  int iVar1;
  longlong lVar2;
  longlong lVar3;
  longlong lVar4;
  undefined8 uVar5;
  undefined *puVar6;
  int *piVar7;
  int *piStackX_10;
  
  piVar7 = (int *)0x0;
  piStackX_10 = (int *)0x0;
  lVar2 = func_0x0001800024e8();
  if (lVar2 == 0) {
code_r0x00018056d13f:
    uVar5 = FUN_180001ce4(&UNK_1807c52c0);
    FUN_180001c38(param_1,&UNK_1807c5308,uVar5);
  }
  else {
    lVar3 = FUN_180001bbc(param_1,&UNK_1807c5340);
    if (lVar3 == 0) goto code_r0x00018056d178;
    lVar4 = func_0x00018074668e(*(undefined8 *)(lVar3 + 0x20));
    if (lVar4 == 0) goto code_r0x00018056d178;
    iVar1 = func_0x0001807466d6(*(undefined8 *)(lVar3 + 0x20),&UNK_1807c5338);
    if (iVar1 != 0) {
      iVar1 = func_0x0001807466d6(*(undefined8 *)(lVar3 + 0x20),&UNK_1807c5328);
      if (iVar1 != 0) goto code_r0x00018056d178;
    }
    iVar1 = FUN_18056cd9c(lVar2,3,&piStackX_10);
    piVar7 = piStackX_10;
    if ((iVar1 != 0) || (piStackX_10 == (int *)0x0)) goto code_r0x00018056d13f;
    if (*piStackX_10 == 1) {
      puVar6 = &UNK_1807c5318;
code_r0x00018056d057:
      uVar5 = FUN_180001ce4(puVar6);
      FUN_180001c38(param_1,&UNK_1807c5308,uVar5);
      uVar5 = FUN_180001ce4(piVar7 + 3);
      puVar6 = &UNK_1807c52f8;
code_r0x00018056d07e:
      FUN_180001c38(param_1,puVar6,uVar5);
      uVar5 = FUN_180001cb0((double)(uint)piVar7[2]);
      puVar6 = &UNK_1807c52ec;
    }
    else {
      if (*piStackX_10 == 2) {
        uVar5 = FUN_180001ce4(&UNK_1807c52e0);
        FUN_180001c38(param_1,&UNK_1807c5308,uVar5);
        uVar5 = FUN_180001ce4(piVar7 + 3);
        puVar6 = &UNK_1807c52d0;
        goto code_r0x00018056d07e;
      }
      if (*piStackX_10 == 3) {
        puVar6 = &UNK_1807c52c8;
        goto code_r0x00018056d057;
      }
      uVar5 = FUN_180001ce4(&UNK_1807c52c0);
      puVar6 = &UNK_1807c5308;
    }
    FUN_180001c38(param_1,puVar6,uVar5);
    uVar5 = FUN_180001cb0((double)(uint)piVar7[1]);
    FUN_180001c38(param_1,&UNK_1807c52b4,uVar5);
    func_0x000180745f26(0);
  }
  uVar5 = FUN_180001cb0();
  FUN_180001c38(param_1,&UNK_1807c52a8,uVar5);
code_r0x00018056d178:
  if (lVar2 != 0) {
    func_0x00018074608e(lVar2);
  }
  if (piVar7 != (int *)0x0) {
    FUN_18008b3e0(piVar7);
  }
  return 0;
}

