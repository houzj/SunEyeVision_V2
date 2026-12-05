
undefined8 * FUN_180039940(undefined8 *param_1,ulonglong *param_2,ulonglong *param_3)

{
  ulonglong uVar1;
  ulonglong uVar2;
  ulonglong *puVar3;
  ulonglong *puVar4;
  ulonglong *puVar5;
  ulonglong *puVar6;
  ulonglong *puVar7;
  ulonglong *puVar8;
  
  puVar3 = param_2 + (((longlong)param_3 - (longlong)param_2 >> 3) -
                      ((longlong)param_3 - (longlong)param_2 >> 0x3f) >> 1);
  FUN_18003a6d0(param_2,puVar3,param_3 + -1);
  puVar6 = puVar3 + 1;
  while (puVar8 = puVar3, param_2 < puVar8) {
    if ((*puVar8 < puVar8[-1]) || (puVar3 = puVar8 + -1, puVar8[-1] < *puVar8)) break;
  }
  puVar3 = puVar6;
  puVar5 = puVar8;
  if (puVar6 < param_3) {
    do {
      puVar3 = puVar6;
      if ((*puVar8 < *puVar6) || (*puVar6 < *puVar8)) break;
      puVar6 = puVar6 + 1;
      puVar3 = puVar6;
    } while (puVar6 < param_3);
  }
joined_r0x0001800399d4:
  do {
    puVar4 = puVar8;
    if (param_3 <= puVar6) {
joined_r0x000180039a13:
      for (; param_2 < puVar8; puVar8 = puVar8 + -1) {
        puVar4 = puVar4 + -1;
        uVar1 = *puVar4;
        if (uVar1 <= *puVar5) {
          if (uVar1 < *puVar5) break;
          puVar5 = puVar5 + -1;
          if (puVar5 != puVar4) {
            uVar2 = *puVar5;
            *puVar5 = uVar1;
            *puVar4 = uVar2;
          }
        }
      }
      if (puVar8 == param_2) {
        if (puVar6 == param_3) {
          *param_1 = puVar5;
          param_1[1] = puVar3;
          return param_1;
        }
        if (puVar3 != puVar6) {
          uVar1 = *puVar5;
          *puVar5 = *puVar3;
          *puVar3 = uVar1;
        }
        uVar1 = *puVar5;
        *puVar5 = *puVar6;
        *puVar6 = uVar1;
        puVar6 = puVar6 + 1;
        puVar3 = puVar3 + 1;
        puVar5 = puVar5 + 1;
      }
      else {
        puVar8 = puVar8 + -1;
        if (puVar6 == param_3) {
          puVar5 = puVar5 + -1;
          if (puVar8 != puVar5) {
            uVar1 = *puVar8;
            *puVar8 = *puVar5;
            *puVar5 = uVar1;
          }
          uVar1 = *puVar5;
          *puVar5 = puVar3[-1];
          puVar3[-1] = uVar1;
          puVar3 = puVar3 + -1;
        }
        else {
          uVar1 = *puVar6;
          *puVar6 = *puVar8;
          *puVar8 = uVar1;
          puVar6 = puVar6 + 1;
        }
      }
      goto joined_r0x0001800399d4;
    }
    uVar1 = *puVar6;
    puVar7 = puVar3;
    if (*puVar5 <= uVar1) {
      if (*puVar5 < uVar1) goto joined_r0x000180039a13;
      puVar7 = puVar3 + 1;
      if (puVar3 != puVar6) {
        uVar2 = *puVar3;
        *puVar3 = uVar1;
        *puVar6 = uVar2;
      }
    }
    puVar6 = puVar6 + 1;
    puVar3 = puVar7;
  } while( true );
}

