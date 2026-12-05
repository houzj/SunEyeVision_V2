
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18056de18(longlong param_1,uint param_2,undefined4 *param_3)

{
  uint uVar1;
  undefined4 uVar2;
  int iVar3;
  longlong lVar4;
  ulonglong uVar5;
  int *piVar6;
  longlong lVar7;
  undefined4 auStackX_8 [2];
  uint uStackX_18;
  undefined4 uStackX_1c;
  undefined1 uStack_20038;
  undefined1 auStack_20037 [131079];
  undefined *puStack_30;
  
  puStack_30 = &UNK_18056de3c;
  lVar4 = FUN_180746640();
  lVar4 = -lVar4;
  uVar5 = _DAT_1808559e0 ^ (ulonglong)(&stack0xffffffffffffffd8 + lVar4);
  *(undefined4 *)((longlong)&uStackX_18 + lVar4) = 0;
  *(undefined2 *)(&stack0x00000028 + lVar4) = 0;
  *(undefined **)((longlong)&puStack_30 + lVar4) = &UNK_18056de78;
  func_0x000180746610(&stack0x0000002a + lVar4,0,0xbc);
  *(undefined4 *)((longlong)&uStackX_1c + lVar4) = 0x41;
  uStack_20038 = 0;
  *(undefined **)((longlong)&puStack_30 + lVar4) = &UNK_18056de95;
  func_0x000180746610(auStack_20037,0,0x1ffff);
  if (param_1 != 0) {
    *(undefined4 *)(&stack0x00000028 + lVar4) = 0x30004;
    *(undefined **)((longlong)&puStack_30 + lVar4) = &UNK_18056deb9;
    func_0x0001800852fc(&uStack_20038);
    *(undefined **)((longlong)&puStack_30 + lVar4) = &UNK_18056decf;
    FUN_180085310(&uStack_20038,0x100,(longlong)&uStackX_1c + lVar4,4);
    *(undefined **)((longlong)&puStack_30 + lVar4) = &UNK_18056dee8;
    FUN_180085310(&uStack_20038,0x300,&stack0x00000028 + lVar4,0xbe);
    *(undefined **)((longlong)&puStack_30 + lVar4) = &UNK_18056def1;
    FUN_180085144(&uStack_20038);
    *(undefined **)((longlong)&puStack_30 + lVar4) = &UNK_18056defe;
    uVar2 = func_0x00018056cd64(&stack0x00000028 + lVar4);
    *(undefined4 *)((longlong)auStackX_8 + lVar4) = uRam000000018085597c;
    *(longlong *)(&stack0x00000000 + lVar4) = (longlong)&uStackX_18 + lVar4;
    *(undefined4 *)(&stack0xfffffffffffffff8 + lVar4) = 0x20000;
    *(undefined **)((longlong)&puStack_30 + lVar4) = &UNK_18056df29;
    iVar3 = FUN_1802227f0(uVar2,&uStack_20038);
    if (iVar3 == 0) {
      *(undefined **)((longlong)&puStack_30 + lVar4) = &UNK_18056df42;
      piVar6 = (int *)FUN_180085374(&uStack_20038,0x102,(longlong)&uStackX_18 + lVar4);
      if (((piVar6 != (int *)0x0) && (*(int *)((longlong)&uStackX_18 + lVar4) == 4)) &&
         (*piVar6 == 0)) {
        *(undefined **)((longlong)&puStack_30 + lVar4) = &UNK_18056df67;
        lVar7 = FUN_180085374(&uStack_20038,0x702,(longlong)&uStackX_18 + lVar4);
        if (lVar7 != 0) {
          uVar1 = *(uint *)((longlong)&uStackX_18 + lVar4);
          if ((uVar1 != 0) && (uVar1 <= param_2)) {
            *(undefined **)((longlong)&puStack_30 + lVar4) = &UNK_18056df8c;
            func_0x000180746604(param_1,lVar7,(longlong)(int)uVar1);
            *param_3 = *(undefined4 *)((longlong)&uStackX_18 + lVar4);
          }
        }
      }
    }
  }
  *(undefined **)((longlong)&puStack_30 + lVar4) = &UNK_18056dfad;
  FUN_180745b60(uVar5 ^ (ulonglong)(&stack0xffffffffffffffd8 + lVar4));
  return;
}

