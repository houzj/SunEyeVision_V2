
undefined4 FUN_1805aa0a0(longlong param_1,longlong param_2,int param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  undefined4 uVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  undefined4 uVar12;
  undefined8 in_stack_ffffffffffffffa0;
  longlong lStack_40;
  longlong *plStack_38;
  undefined8 *puStack_30;
  undefined8 *puStack_28;
  undefined8 uStack_20;
  
  uVar12 = (undefined4)((ulonglong)in_stack_ffffffffffffffa0 >> 0x20);
  if ((param_2 == 0) || (param_3 < 1)) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar7 = FUN_18057a310();
      FUN_18057a4b0(uVar7,4,&UNK_1807ce910,&UNK_1807ce8e0,0x5b);
    }
    return 0xe0000001;
  }
  cVar4 = FUN_18057a5b0(2);
  if (cVar4 != '\0') {
    uVar7 = FUN_18057a310();
    FUN_18057a4b0(uVar7,2,&UNK_1807ce880,&UNK_1807ce8e0,0x5e);
  }
  puStack_30 = (undefined8 *)0x0;
  puStack_28 = (undefined8 *)0x0;
  uStack_20 = 0;
  iVar5 = FUN_18058ce70(param_2,param_3,&UNK_1807cc60c,&puStack_30);
  puVar11 = puStack_28;
  puVar10 = puStack_30;
  if ((iVar5 == 0) && (5 < (ulonglong)((longlong)puStack_28 - (longlong)puStack_30 >> 5))) {
    puVar8 = puStack_30;
    if (0xf < (ulonglong)puStack_30[3]) {
      puVar8 = (undefined8 *)*puStack_30;
    }
    uVar6 = atoi(puVar8);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    cVar4 = FUN_1805f7c60(0x180879580,uVar6);
    if (cVar4 == '\0') {
      if ((uRam000000018087957c & 1) == 0) {
        uRam000000018087957c = uRam000000018087957c | 1;
        FUN_1805d2e40();
        FUN_180745c88(&UNK_18075ec30);
      }
      cVar4 = FUN_1805f8100(0x180879580);
      if (cVar4 == '\0') {
        if ((uRam000000018087957c & 1) == 0) {
          uRam000000018087957c = uRam000000018087957c | 1;
          FUN_1805d2e40();
          FUN_180745c88(&UNK_18075ec30);
        }
        FUN_1805dd580(0x180879580,&lStack_40,uVar6);
        if (lStack_40 == 0) {
          cVar4 = FUN_18057a5b0(4);
          if (cVar4 != '\0') {
            uVar7 = FUN_18057a310();
            FUN_18057a4b0(uVar7,4,&UNK_1807ce940,&UNK_1807ce8e0,0x84,CONCAT44(uVar12,uVar6));
          }
          plVar3 = plStack_38;
          uVar12 = 0xe0000316;
          puVar8 = puVar10;
          if (plStack_38 != (longlong *)0x0) {
            LOCK();
            plVar1 = plStack_38 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            puVar8 = puStack_30;
            puVar11 = puStack_28;
            puVar10 = puStack_30;
            if ((int)*plVar1 == 0) {
              (**(code **)*plStack_38)(plStack_38);
              LOCK();
              piVar2 = (int *)((longlong)plVar3 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              puVar8 = puStack_30;
              puVar11 = puStack_28;
              puVar10 = puStack_30;
              if (*piVar2 == 0) {
                (**(code **)(*plStack_38 + 8))();
                puVar8 = puStack_30;
                puVar11 = puStack_28;
                puVar10 = puStack_30;
              }
            }
          }
          for (; puVar8 != puVar11; puVar8 = puVar8 + 4) {
            if (0xf < (ulonglong)puVar8[3]) {
              __3_YAXPEAX_Z(*puVar8);
            }
            puVar8[3] = 0xf;
            puVar8[2] = 0;
            *(undefined1 *)puVar8 = 0;
          }
        }
        else {
          *(undefined4 *)(param_1 + 0x150) = uVar6;
          puVar8 = puVar10 + 4;
          if (0xf < (ulonglong)puVar10[7]) {
            puVar8 = (undefined8 *)*puVar8;
          }
          uVar6 = atoi(puVar8);
          *(undefined4 *)(param_1 + 0x78) = uVar6;
          if ((undefined8 *)(param_1 + 0x58) != puVar10 + 8) {
            FUN_180577f30((undefined8 *)(param_1 + 0x58),puVar10 + 8,0,0xffffffffffffffff);
          }
          puVar8 = (undefined8 *)(param_1 + 0x10);
          if (puVar8 != puVar10 + 0xc) {
            FUN_180577f30(puVar8,puVar10 + 0xc,0,0xffffffffffffffff);
          }
          if ((undefined8 *)(param_1 + 0x30) != puVar10 + 0x10) {
            FUN_180577f30((undefined8 *)(param_1 + 0x30),puVar10 + 0x10,0,0xffffffffffffffff);
          }
          puVar9 = puVar10 + 0x14;
          if (0xf < (ulonglong)puVar10[0x17]) {
            puVar9 = (undefined8 *)*puVar9;
          }
          iVar5 = atoi(puVar9);
          *(bool *)(param_1 + 0x50) = iVar5 != 0;
          *(undefined1 *)(param_1 + 0x7c) = 1;
          if ((uRam0000000180879578 & 1) == 0) {
            uRam0000000180879578 = uRam0000000180879578 | 1;
            FUN_1805a6e80();
            FUN_180745c88(&UNK_18075e9f0);
          }
          if (lRam0000000180879478 != 0) {
            SetEvent();
          }
          cVar4 = FUN_18057a5b0(2);
          if (cVar4 != '\0') {
            if (0xf < *(ulonglong *)(param_1 + 0x28)) {
              puVar8 = (undefined8 *)*puVar8;
            }
            if ((uRam00000001808793b0 & 1) == 0) {
              uRam00000001808793b0 = uRam00000001808793b0 | 1;
              uRam0000000180879360 = 1;
              uRam0000000180879368 = 0;
              uRam0000000180879370 = 0;
              uRam0000000180879378 = 0;
              uRam0000000180879380 = 0;
              uRam0000000180879388 = 0;
              uRam0000000180879390 = 0;
              uRam0000000180879398 = 0;
              uRam00000001808793a0 = 0;
              FUN_180745c88(&UNK_18075e4e0);
            }
            FUN_18057a4b0(0x180879360,2,&UNK_1807ce970,&UNK_1807ce8e0,0xa8,
                          CONCAT44(uVar12,*(undefined4 *)(param_1 + 0x150)),
                          *(undefined4 *)(param_1 + 0x78),puVar8);
          }
          plVar3 = plStack_38;
          if (plStack_38 != (longlong *)0x0) {
            LOCK();
            plVar1 = plStack_38 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            puVar10 = puStack_30;
            puVar11 = puStack_28;
            if ((int)*plVar1 == 0) {
              (**(code **)*plStack_38)(plStack_38);
              LOCK();
              piVar2 = (int *)((longlong)plVar3 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              puVar10 = puStack_30;
              puVar11 = puStack_28;
              if (*piVar2 == 0) {
                (**(code **)(*plStack_38 + 8))();
                puVar10 = puStack_30;
                puVar11 = puStack_28;
              }
            }
          }
          uVar12 = 0;
          for (puVar8 = puVar10; puVar8 != puVar11; puVar8 = puVar8 + 4) {
            if (0xf < (ulonglong)puVar8[3]) {
              __3_YAXPEAX_Z(*puVar8);
            }
            puVar8[3] = 0xf;
            puVar8[2] = 0;
            *(undefined1 *)puVar8 = 0;
          }
        }
      }
      else {
        cVar4 = FUN_18057a5b0(4);
        if (cVar4 != '\0') {
          uVar7 = FUN_18057a310();
          FUN_18057a4b0(uVar7,4,&UNK_1807ce9e8,&UNK_1807ce8e0,0x7b);
        }
        uVar12 = 0xe0000333;
        for (puVar8 = puVar10; puVar8 != puVar11; puVar8 = puVar8 + 4) {
          if (0xf < (ulonglong)puVar8[3]) {
            __3_YAXPEAX_Z(*puVar8);
          }
          puVar8[3] = 0xf;
          puVar8[2] = 0;
          *(undefined1 *)puVar8 = 0;
        }
      }
    }
    else {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar7 = FUN_18057a310();
        FUN_18057a4b0(uVar7,4,&UNK_1807ce9b8,&UNK_1807ce8e0,0x73,CONCAT44(uVar12,uVar6));
      }
      uVar12 = 0xe0000333;
      for (puVar8 = puVar10; puVar8 != puVar11; puVar8 = puVar8 + 4) {
        if (0xf < (ulonglong)puVar8[3]) {
          __3_YAXPEAX_Z(*puVar8);
        }
        puVar8[3] = 0xf;
        puVar8[2] = 0;
        *(undefined1 *)puVar8 = 0;
      }
    }
  }
  else {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar7 = FUN_18057a310();
      FUN_18057a4b0(uVar7,4,&UNK_1807ce8b0,&UNK_1807ce8e0,0x68,
                    (longlong)puVar11 - (longlong)puVar10 >> 5,6);
    }
    uVar12 = 0xe0000109;
    puVar8 = puVar10;
    if (puVar10 == (undefined8 *)0x0) goto code_r0x0001805aa653;
    for (; puVar8 != puVar11; puVar8 = puVar8 + 4) {
      if (0xf < (ulonglong)puVar8[3]) {
        __3_YAXPEAX_Z(*puVar8);
      }
      puVar8[3] = 0xf;
      puVar8[2] = 0;
      *(undefined1 *)puVar8 = 0;
    }
  }
  __3_YAXPEAX_Z(puVar10);
code_r0x0001805aa653:
  cVar4 = FUN_18057a5b0(2);
  if (cVar4 != '\0') {
    uVar7 = FUN_18057a310();
    FUN_18057a4b0(uVar7,2,&UNK_1807cea50,&UNK_1807ce8e0,0xab);
  }
  return uVar12;
}

