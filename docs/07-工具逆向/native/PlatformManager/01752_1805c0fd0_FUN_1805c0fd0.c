
undefined8
FUN_1805c0fd0(undefined8 *param_1,int param_2,longlong *param_3,longlong *param_4,longlong *param_5)

{
  code *pcVar1;
  longlong *plVar2;
  char cVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined8 **ppuVar7;
  longlong lVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  longlong *plVar12;
  longlong lVar13;
  longlong *plVar14;
  undefined8 *puStackX_8;
  int aiStackX_10 [2];
  longlong in_stack_ffffffffffffff78;
  undefined4 uVar15;
  undefined8 *puStack_78;
  undefined8 *puStack_70;
  undefined8 *puStack_68;
  int *piStack_60;
  undefined8 *puStack_58;
  undefined8 uStack_50;
  undefined8 *puStack_48;
  longlong lStack_40;
  
  uStack_50 = 0xfffffffffffffffe;
  puStackX_8 = param_1;
  if (param_2 == 1) {
    if (param_5 != param_3) {
      FUN_1805a1ad0(param_5,*(undefined8 *)(*param_5 + 8));
      *(longlong *)(*param_5 + 8) = *param_5;
      *(longlong *)*param_5 = *param_5;
      *(longlong *)(*param_5 + 0x10) = *param_5;
      param_5[1] = 0;
      FUN_1805c23c0(param_5,param_3,0);
    }
  }
  else {
    aiStackX_10[0] = -1;
    plVar12 = *(longlong **)*param_3;
    if (plVar12 != (longlong *)*param_3) {
      do {
        uVar15 = (undefined4)((ulonglong)in_stack_ffffffffffffff78 >> 0x20);
        puVar4 = (undefined8 *)*param_4;
        puVar11 = puVar4;
        if (*(char *)((longlong)puVar4[1] + 0x19) == '\0') {
          puVar10 = (undefined8 *)puVar4[1];
          do {
            if (*(int *)(puVar10 + 4) < (int)plVar12[4]) {
              puVar5 = (undefined8 *)puVar10[2];
            }
            else {
              puVar5 = (undefined8 *)*puVar10;
              puVar11 = puVar10;
            }
            puVar10 = puVar5;
          } while (*(char *)((longlong)puVar5 + 0x19) == '\0');
        }
        if ((puVar11 == puVar4) || ((int)plVar12[4] < *(int *)(puVar11 + 4))) {
          puStack_78 = puVar4;
          ppuVar7 = &puStack_78;
        }
        else {
          ppuVar7 = &puStackX_8;
          puStackX_8 = puVar11;
        }
        puVar11 = *ppuVar7;
        if (puVar11 == puVar4) {
          cVar3 = FUN_18057a5b0(4);
          if (cVar3 != '\0') {
            uVar9 = FUN_18057a310();
            FUN_18057a4b0(uVar9,4,&UNK_1807d17a8,&UNK_1807d1830,CONCAT44(uVar15,0x113));
          }
          return 0xe0000302;
        }
        aiStackX_10[0] = *(int *)(puVar11 + 5);
        lStack_40 = 0;
        puVar4 = (undefined8 *)FUN_1805a18b0(puVar11,0,0);
        puStack_48 = puVar4;
        plVar14 = *(longlong **)plVar12[5];
        lVar13 = 0;
        if (plVar14 != (longlong *)plVar12[5]) {
          do {
            uVar15 = (undefined4)((ulonglong)in_stack_ffffffffffffff78 >> 0x20);
            puVar11 = (undefined8 *)*param_4;
            puVar10 = puVar11;
            if (*(char *)((longlong)puVar11[1] + 0x19) == '\0') {
              puVar5 = (undefined8 *)puVar11[1];
              do {
                if (*(int *)(puVar5 + 4) < (int)plVar14[2]) {
                  puVar6 = (undefined8 *)puVar5[2];
                }
                else {
                  puVar6 = (undefined8 *)*puVar5;
                  puVar10 = puVar5;
                }
                puVar5 = puVar6;
              } while (*(char *)((longlong)puVar6 + 0x19) == '\0');
            }
            if ((puVar10 == puVar11) || ((int)plVar14[2] < *(int *)(puVar10 + 4))) {
              puStack_68 = puVar11;
              ppuVar7 = &puStack_68;
            }
            else {
              puStack_70 = puVar10;
              ppuVar7 = &puStack_70;
            }
            if (*ppuVar7 == puVar11) {
              cVar3 = FUN_18057a5b0(4);
              if (cVar3 != '\0') {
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
                FUN_18057a4b0(0x180879360,4,&UNK_1807d17d8,&UNK_1807d1830,CONCAT44(uVar15,0x121),
                              (int)plVar14[2]);
              }
              puVar11 = (undefined8 *)*puVar4;
              *puVar4 = puVar4;
              puVar4[1] = puVar4;
              while (puVar11 != puVar4) {
                puVar11 = (undefined8 *)*puVar11;
                __3_YAXPEAX_Z();
              }
              __3_YAXPEAX_Z(puVar4);
              return 0xe0000302;
            }
            lVar8 = FUN_1805a2b50(puVar11,puVar4,puVar4[1],*ppuVar7 + 5);
            if (lVar13 == 0xaaaaaaaaaaaaaa9) {
              __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
              pcVar1 = (code *)swi(3);
              uVar9 = (*pcVar1)();
              return uVar9;
            }
            lStack_40 = lVar13 + 1;
            puVar4[1] = lVar8;
            **(longlong **)(lVar8 + 8) = lVar8;
            plVar14 = (longlong *)*plVar14;
            lVar13 = lVar13 + 1;
          } while (plVar14 != (longlong *)plVar12[5]);
        }
        puVar11 = (undefined8 *)*param_5;
        cVar3 = *(char *)((longlong)puVar11[1] + 0x19);
        puVar10 = puVar11;
        puVar5 = (undefined8 *)puVar11[1];
        while (cVar3 == '\0') {
          if (*(int *)(puVar5 + 4) < aiStackX_10[0]) {
            puVar6 = (undefined8 *)puVar5[2];
            puVar5 = puVar10;
          }
          else {
            puVar6 = (undefined8 *)*puVar5;
          }
          puVar10 = puVar5;
          puVar5 = puVar6;
          cVar3 = *(char *)((longlong)puVar6 + 0x19);
        }
        if ((puVar10 == puVar11) || (aiStackX_10[0] < *(int *)(puVar10 + 4))) {
          piStack_60 = aiStackX_10;
          in_stack_ffffffffffffff78 = FUN_1805a33a0(param_5,aiStackX_10[0],&piStack_60);
          FUN_1805a3420(param_5,&puStack_58,puVar10,in_stack_ffffffffffffff78 + 0x20,
                        in_stack_ffffffffffffff78);
          puVar10 = puStack_58;
        }
        if ((undefined8 **)(puVar10 + 5) != &puStack_48) {
          FUN_1805a2030(puVar10 + 5,*puVar4);
        }
        puVar11 = (undefined8 *)*puVar4;
        *puVar4 = puVar4;
        puVar4[1] = puVar4;
        lStack_40 = 0;
        while (puVar11 != puVar4) {
          puVar11 = (undefined8 *)*puVar11;
          __3_YAXPEAX_Z();
        }
        __3_YAXPEAX_Z(puVar4);
        if (*(char *)((longlong)plVar12 + 0x19) == '\0') {
          plVar14 = (longlong *)plVar12[2];
          if (*(char *)((longlong)plVar14 + 0x19) == '\0') {
            cVar3 = *(char *)(*plVar14 + 0x19);
            plVar12 = plVar14;
            plVar14 = (longlong *)*plVar14;
            while (cVar3 == '\0') {
              cVar3 = *(char *)(*plVar14 + 0x19);
              plVar12 = plVar14;
              plVar14 = (longlong *)*plVar14;
            }
          }
          else {
            cVar3 = *(char *)(plVar12[1] + 0x19);
            plVar2 = (longlong *)plVar12[1];
            plVar14 = plVar12;
            while ((plVar12 = plVar2, cVar3 == '\0' && (plVar14 == (longlong *)plVar12[2]))) {
              cVar3 = *(char *)(plVar12[1] + 0x19);
              plVar2 = (longlong *)plVar12[1];
              plVar14 = plVar12;
            }
          }
        }
      } while (plVar12 != (longlong *)*param_3);
    }
  }
  return 0;
}

