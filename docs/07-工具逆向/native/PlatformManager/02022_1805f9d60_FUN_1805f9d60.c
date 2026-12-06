
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805f9d60(undefined8 param_1,longlong *param_2)

{
  longlong *plVar1;
  int *piVar2;
  undefined4 uVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  char cVar6;
  int iVar7;
  longlong *plVar8;
  undefined8 uVar9;
  undefined1 auStack_c8 [32];
  undefined4 *puStack_a8;
  undefined4 uStack_a0;
  undefined4 uStack_98;
  undefined4 auStack_88 [2];
  longlong *plStack_80;
  longlong *plStack_78;
  longlong lStack_70;
  longlong lStack_68;
  undefined1 *puStack_60;
  longlong lStack_58;
  undefined8 uStack_50;
  longlong *plStack_48;
  undefined1 uStack_40;
  undefined4 uStack_3f;
  undefined2 uStack_3b;
  undefined1 uStack_39;
  ulonglong uStack_38;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  if (param_2[1] != 0) {
    iVar7 = 0;
    puVar4 = (undefined8 *)*param_2;
    for (puVar5 = (undefined8 *)*puVar4; puVar5 != puVar4; puVar5 = (undefined8 *)*puVar5) {
      uVar3 = *(undefined4 *)(puVar5 + 3);
      auStack_88[0] = 10999;
      puStack_a8 = auStack_88;
      FUN_1805f8300(param_1,&plStack_80,*(undefined4 *)((longlong)puVar5 + 0x1c),uVar3);
      if (plStack_80 == (longlong *)0x0) {
        cVar6 = FUN_18057a5b0(4);
        if (cVar6 != '\0') {
          uVar9 = FUN_18057a310();
          puStack_a8 = (undefined4 *)CONCAT44(puStack_a8._4_4_,0x27a3);
          uStack_a0 = uVar3;
          FUN_18057a4b0(uVar9,4,&UNK_1807db7c0,&UNK_1807dc5a0);
        }
code_r0x0001805fa045:
        if (plStack_78 != (longlong *)0x0) {
          LOCK();
          plVar8 = plStack_78 + 1;
          *(int *)plVar8 = (int)*plVar8 + -1;
          UNLOCK();
          if ((int)*plVar8 == 0) {
            (**(code **)*plStack_78)(plStack_78);
            LOCK();
            piVar2 = (int *)((longlong)plStack_78 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plStack_78 + 8))(plStack_78);
            }
          }
        }
        break;
      }
      plVar8 = (longlong *)FUN_180746068(0x218,0x180878bb9);
      plStack_48 = plVar8;
      if (plVar8 == (longlong *)0x0) {
        plVar8 = (longlong *)0x0;
      }
      else {
        FUN_180652860(plVar8);
        *plVar8 = (longlong)&UNK_1807e60b8;
      }
      if (plVar8 == (longlong *)0x0) {
        cVar6 = FUN_18057a5b0(4);
        if (cVar6 != '\0') {
          uVar9 = FUN_18057a310();
          uStack_a0 = *(undefined4 *)(puVar5 + 2);
          puStack_a8 = (undefined4 *)CONCAT44(puStack_a8._4_4_,0x27ac);
          FUN_18057a4b0(uVar9,4,&UNK_1807dc570,&UNK_1807dc5a0);
        }
        goto code_r0x0001805fa045;
      }
      (**(code **)(*plVar8 + 0x40))(plVar8,*(undefined4 *)(puVar5 + 2),0);
      if (iVar7 == 0) {
        puStack_60 = (undefined1 *)0x0;
        lStack_58 = 0;
        lStack_68 = (longlong)(puVar5 + 4);
        if (0xf < (ulonglong)puVar5[7]) {
          lStack_68 = *(longlong *)lStack_68;
        }
        lStack_70 = (longlong)(puVar5 + 8);
        if (0xf < (ulonglong)puVar5[0xb]) {
          lStack_70 = *(longlong *)lStack_70;
        }
        uStack_40 = 0;
        uStack_3f = 0;
        uStack_3b = 0;
        uStack_39 = 0;
        _snprintf(&uStack_40,7,&UNK_1807c90b0,*(undefined4 *)((longlong)puVar5 + 0x14));
        puStack_60 = &uStack_40;
        lStack_58 = (longlong)(puVar5 + 0xc);
        if (0xf < (ulonglong)puVar5[0xf]) {
          lStack_58 = *(longlong *)lStack_58;
        }
        FUN_180652e70(plVar8,&lStack_70,*(undefined4 *)(puVar5 + 2));
        (**(code **)(*plVar8 + 0xe8))(plVar8,auStack_88[0]);
        iVar7 = (**(code **)(*plStack_80 + 0x138))
                          (plStack_80,*(undefined4 *)((longlong)puVar5 + 0x14),plVar8);
        if (iVar7 != 0) {
          cVar6 = FUN_18057a5b0(4);
          if (cVar6 != '\0') {
            uVar9 = FUN_18057a310();
            uStack_98 = *(undefined4 *)(puVar5 + 2);
            puStack_a8 = (undefined4 *)CONCAT44(puStack_a8._4_4_,0x27c6);
            uStack_a0 = uVar3;
            FUN_18057a4b0(uVar9,4,&UNK_1807dc500,&UNK_1807dc5a0);
          }
          goto code_r0x0001805f9f7c;
        }
      }
      else {
        cVar6 = FUN_18057a5b0(4);
        if (cVar6 != '\0') {
          uVar9 = FUN_18057a310();
          uStack_a0 = *(undefined4 *)(puVar5 + 2);
          puStack_a8 = (undefined4 *)CONCAT44(puStack_a8._4_4_,0x27b4);
          FUN_18057a4b0(uVar9,4,&UNK_1807dc540,&UNK_1807dc5a0);
        }
code_r0x0001805f9f7c:
        (**(code **)*plVar8)(plVar8,1);
      }
      plVar8 = plStack_78;
      if (plStack_78 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_78 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_78)(plStack_78);
          LOCK();
          piVar2 = (int *)((longlong)plVar8 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar8 + 8))(plVar8);
          }
        }
      }
    }
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_c8);
  return;
}

