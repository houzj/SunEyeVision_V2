
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18056d480(undefined4 param_1,undefined4 param_2,longlong param_3,undefined8 param_4,
                  int *param_5)

{
  int *piVar1;
  undefined4 uVar2;
  int iVar3;
  longlong lVar4;
  ulonglong uVar5;
  int *piVar6;
  longlong lVar7;
  longlong lStackX_8;
  undefined4 auStackX_10 [4];
  int iStackX_20;
  undefined4 uStackX_24;
  undefined1 auStack_20038 [131088];
  undefined *puStack_28;
  
  puStack_28 = &UNK_18056d497;
  lVar4 = FUN_180746640();
  piVar1 = param_5;
  lVar4 = -lVar4;
  uVar5 = _DAT_1808559e0 ^ (ulonglong)(&stack0xffffffffffffffe0 + lVar4);
  *(undefined4 *)((longlong)&uStackX_24 + lVar4) = 0;
  *(undefined4 *)((longlong)&iStackX_20 + lVar4) = 0;
  *(undefined4 *)((longlong)&param_5 + lVar4) = param_1;
  *(undefined4 *)((longlong)&param_5 + lVar4 + 4) = param_2;
  *(undefined **)((longlong)&puStack_28 + lVar4) = &UNK_18056d4d3;
  func_0x0001800852fc(auStack_20038);
  *(undefined4 *)((longlong)&uStackX_24 + lVar4) = 0x15;
  *(undefined4 *)(&stack0x00000030 + lVar4) = 1;
  *(undefined **)((longlong)&puStack_28 + lVar4) = &UNK_18056d4f1;
  func_0x0001807466a6(&stack0x00000044 + lVar4,param_3 + 0x44);
  *(undefined **)((longlong)&puStack_28 + lVar4) = &UNK_18056d517;
  FUN_180085310(auStack_20038,0x103,&stack0x00000030 + lVar4,0x58);
  *(undefined **)((longlong)&puStack_28 + lVar4) = &UNK_18056d530;
  FUN_180085310(auStack_20038,0x100,(longlong)&uStackX_24 + lVar4,4);
  *(undefined **)((longlong)&puStack_28 + lVar4) = &UNK_18056d548;
  FUN_180085310(auStack_20038,0x300,param_3 + 0x28,0xbe);
  *(undefined **)((longlong)&puStack_28 + lVar4) = &UNK_18056d561;
  FUN_180085310(auStack_20038,0x806,(longlong)&param_5 + lVar4,4);
  *(undefined **)((longlong)&puStack_28 + lVar4) = &UNK_18056d57a;
  FUN_180085310(auStack_20038,0x804,(longlong)&param_5 + lVar4 + 4,4);
  *(undefined **)((longlong)&puStack_28 + lVar4) = &UNK_18056d583;
  FUN_180085144(auStack_20038);
  *(undefined **)((longlong)&puStack_28 + lVar4) = &UNK_18056d58f;
  uVar2 = func_0x00018056cd64(param_3 + 0x28);
  *(undefined4 *)((longlong)auStackX_10 + lVar4) = uRam0000000180855978;
  *(longlong *)((longlong)&lStackX_8 + lVar4) = (longlong)&iStackX_20 + lVar4;
  *(undefined4 *)(&stack0x00000000 + lVar4) = 0x20000;
  *(undefined **)((longlong)&puStack_28 + lVar4) = &UNK_18056d5ba;
  iVar3 = FUN_1802227f0(uVar2,auStack_20038);
  if ((iVar3 == 0) && (*(int *)((longlong)&iStackX_20 + lVar4) != 0)) {
    *(undefined **)((longlong)&puStack_28 + lVar4) = &UNK_18056d5d7;
    piVar6 = (int *)FUN_180085374(auStack_20038,0x102,(longlong)&iStackX_20 + lVar4);
    if ((piVar6 != (int *)0x0) && ((*(int *)((longlong)&iStackX_20 + lVar4) != 0 && (*piVar6 == 0)))
       ) {
      *(undefined **)((longlong)&puStack_28 + lVar4) = &UNK_18056d5fc;
      lVar7 = FUN_180085374(auStack_20038,0x803,(longlong)&iStackX_20 + lVar4);
      if (lVar7 != 0) {
        iVar3 = *(int *)((longlong)&iStackX_20 + lVar4);
        *piVar1 = iVar3;
        *(undefined **)((longlong)&puStack_28 + lVar4) = &UNK_18056d616;
        func_0x000180746604(param_4,lVar7,(longlong)iVar3);
      }
    }
  }
  *(undefined **)((longlong)&puStack_28 + lVar4) = &UNK_18056d62e;
  FUN_180745b60(uVar5 ^ (ulonglong)(&stack0xffffffffffffffe0 + lVar4));
  return;
}

