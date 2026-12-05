
void FUN_180149668(longlong param_1,longlong param_2,longlong param_3)

{
  uint uVar1;
  int iVar2;
  undefined4 uVar3;
  uint *puVar4;
  uint *puVar5;
  longlong lVar6;
  uint *puVar7;
  ulonglong uVar8;
  longlong lVar9;
  undefined8 uVar10;
  undefined8 uVar11;
  uint *puVar12;
  uint uStackX_18;
  uint *puStackX_20;
  
  uVar8 = 0;
  uVar1 = *(uint *)(param_3 + 0x38);
  *(undefined4 *)(param_3 + 0xa0) = 0;
  if ((uVar1 & 1) != 0) {
    if ((uVar1 & 4) != 0) {
      return;
    }
    *(uint *)(param_3 + 0x38) = uVar1 | 4;
    *(undefined8 *)(param_3 + 0x30) = *(undefined8 *)(param_1 + 0x58);
    *(longlong *)(param_1 + 0x58) = param_3;
    return;
  }
  puVar12 = *(uint **)(param_3 + 200);
  if (*(int *)(param_2 + 0x20) < 0) {
    uVar3 = func_0x000180152d20();
    FUN_180148494(param_1,uVar3);
    uVar11 = 0xffffffff;
    uVar10 = 0;
  }
  else {
    if (*(longlong *)(param_2 + 0x28) != 0) {
      do {
        lVar9 = 0;
        puVar5 = (uint *)0x0;
        puVar12 = (uint *)((longlong)puVar12 + uVar8);
        if (*(longlong *)(param_3 + 0xc0) == 0) {
          iVar2 = func_0x000180746700(*(undefined8 *)(param_3 + 0xb0),puVar12 + 3,puVar12[2] >> 1);
          if ((iVar2 == 0) ||
             (iVar2 = func_0x000180746700(*(undefined8 *)(param_3 + 0xb8),puVar12 + 3,
                                          puVar12[2] >> 1), iVar2 == 0)) {
            if (*(longlong *)(param_3 + 0xc0) != 0) goto code_r0x00018014973f;
            uStackX_18 = 0xffffffff;
            puVar4 = *(uint **)(param_3 + 0xb0);
            goto code_r0x00018014989c;
          }
        }
        else {
code_r0x00018014973f:
          puVar4 = (uint *)0x0;
          if ((puVar12[1] != 2) && (puVar12[1] != 4)) {
            iVar2 = func_0x0001807466fa();
            lVar6 = (longlong)(int)(iVar2 + 2 + (puVar12[2] >> 1));
            puVar4 = (uint *)func_0x000180746094(lVar6 * 2);
            puStackX_20 = puVar4;
            if (puVar4 == (uint *)0x0) {
              FUN_180149034(0xe,&UNK_1807c4840);
            }
            func_0x000180745f3e(puVar4,lVar6,&UNK_1807c4888,*(undefined8 *)(param_3 + 0xc0),
                                puVar12[2] >> 1,puVar12 + 3);
            *(undefined2 *)((longlong)puVar4 + lVar6 * 2 + -2) = 0;
            iVar2 = GetLongPathNameW(puVar4,0,0);
            puVar7 = puVar5;
            if (iVar2 != 0) {
              puVar5 = (uint *)func_0x000180746094((longlong)iVar2 * 2);
              if (puVar5 == (uint *)0x0) {
                FUN_180149034(0xe,&UNK_1807c4840);
              }
              iVar2 = GetLongPathNameW(puVar4,puVar5,iVar2);
              puVar7 = (uint *)0x0;
              if (iVar2 == 0) {
                func_0x00018074608e(puVar5);
              }
              else {
                *(undefined2 *)((longlong)puVar5 + (longlong)iVar2 * 2) = 0;
                puVar7 = puVar5;
              }
            }
            func_0x00018074608e(puVar4);
            puVar5 = (uint *)0x0;
            if (puVar7 != (uint *)0x0) {
              iVar2 = FUN_18014950c(puVar7,0,&puStackX_20);
              func_0x00018074608e();
              puVar5 = (uint *)0x0;
              if (iVar2 == 0) {
                uStackX_18 = 0xffffffff;
                puVar5 = puStackX_20;
              }
              puVar4 = puStackX_20;
              if (puVar5 != (uint *)0x0) goto code_r0x00018014989c;
            }
            uStackX_18 = puVar12[2] >> 1;
            puVar4 = puVar12 + 3;
          }
code_r0x00018014989c:
          if (puVar4 != (uint *)0x0) {
            iVar2 = FUN_180152a08(puVar4,(longlong)(int)uStackX_18,0,0);
            if (iVar2 != 0) {
              lVar6 = func_0x000180746094((longlong)(iVar2 + 1));
              if (lVar6 == 0) {
                FUN_180149034(0xe,&UNK_1807c4840);
              }
              iVar2 = FUN_180152a08(puVar4,(longlong)(int)uStackX_18,lVar6,(longlong)iVar2);
              lVar9 = 0;
              if (iVar2 == 0) {
                func_0x00018074608e(lVar6);
              }
              else {
                *(undefined1 *)(iVar2 + lVar6) = 0;
                lVar9 = lVar6;
              }
            }
          }
          uVar1 = puVar12[1];
          if (uVar1 != 0) {
            if (uVar1 < 3) {
code_r0x000180149926:
              uVar10 = 1;
            }
            else {
              if (uVar1 != 3) {
                if ((uVar1 < 4) || (5 < uVar1)) goto code_r0x00018014993b;
                goto code_r0x000180149926;
              }
              uVar10 = 2;
            }
            (**(code **)(param_3 + 0xa8))(param_3,lVar9,uVar10);
          }
code_r0x00018014993b:
          func_0x00018074608e(lVar9);
          func_0x00018074608e(puVar5);
        }
        uVar8 = (ulonglong)*puVar12;
      } while ((*puVar12 != 0) && ((*(byte *)(param_3 + 0x38) & 1) == 0));
      goto code_r0x000180149998;
    }
    uVar11 = 0;
    uVar10 = 2;
  }
  (**(code **)(param_3 + 0xa8))(param_3,0,uVar10,uVar11);
code_r0x000180149998:
  uVar1 = *(uint *)(param_3 + 0x38);
  if ((uVar1 & 1) == 0) {
    FUN_180149440(param_1,param_3);
  }
  else if ((uVar1 & 4) == 0) {
    *(uint *)(param_3 + 0x38) = uVar1 | 4;
    *(undefined8 *)(param_3 + 0x30) = *(undefined8 *)(param_1 + 0x58);
    *(longlong *)(param_1 + 0x58) = param_3;
  }
  return;
}

