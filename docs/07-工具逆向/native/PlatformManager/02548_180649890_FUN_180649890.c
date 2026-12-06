
void FUN_180649890(undefined8 *param_1,longlong param_2)

{
  ulonglong uVar1;
  short *psVar2;
  short *psVar3;
  undefined8 *puVar4;
  longlong lVar5;
  undefined4 uVar6;
  short *psVar7;
  undefined *puVar8;
  undefined4 in_XMM0_Da;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  longlong lStackX_8;
  longlong lStackX_10;
  undefined4 uStack_48;
  undefined4 uStack_44;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  undefined8 uStack_38;
  
  psVar3 = (short *)*param_1;
  psVar2 = psVar3 + param_1[1];
  lStackX_8 = param_2;
  do {
    if (psVar3 == psVar2) {
      return;
    }
    psVar7 = psVar3;
    if (*psVar3 != 0x7b) {
      while (*psVar7 != 0x7b) {
        psVar7 = psVar7 + 1;
        if (psVar7 == psVar2) {
          if (psVar3 == psVar2) {
            return;
          }
          FUN_18064a5a0(&lStackX_8,psVar3,psVar2);
          return;
        }
      }
      if (psVar3 != psVar7) {
        in_XMM0_Da = FUN_18064a5a0(&lStackX_8,psVar3,psVar7);
      }
    }
    psVar7 = psVar7 + 1;
    if (psVar7 == psVar2) {
      puVar8 = &UNK_1807c9fd8;
      goto code_r0x000180649a1c;
    }
    if ((char)*psVar7 == '}') {
      uVar6 = FUN_180585040(param_2);
      FUN_180584bf0(param_2,&uStack_48,uVar6);
      *(undefined4 *)(param_2 + 0x48) = uStack_48;
      *(undefined4 *)(param_2 + 0x4c) = uStack_44;
      *(undefined4 *)(param_2 + 0x50) = uStack_40;
      *(undefined4 *)(param_2 + 0x54) = uStack_3c;
      *(undefined8 *)(param_2 + 0x58) = uStack_38;
      in_XMM0_Da = FUN_18064a850(param_2,psVar7);
    }
    else if (*psVar7 == 0x7b) {
      puVar4 = *(undefined8 **)(param_2 + 0x18);
      lVar5 = puVar4[2];
      uVar1 = lVar5 + 1;
      if ((ulonglong)puVar4[3] < uVar1) {
        (**(code **)*puVar4)(puVar4,uVar1);
      }
      puVar4[2] = uVar1;
      in_XMM0_Da = memmove(puVar4[1] + lVar5 * 2,psVar7,2);
      *(undefined8 **)(param_2 + 0x18) = puVar4;
    }
    else {
      lStackX_10 = param_2;
      psVar7 = (short *)FUN_18064aae0(psVar7,psVar2,&lStackX_10);
      if (psVar7 == psVar2) {
code_r0x000180649a0c:
        puVar8 = &UNK_1807ca010;
        in_XMM0_Da = extraout_XMM0_Da;
code_r0x000180649a1c:
        FUN_180579f60(in_XMM0_Da,puVar8);
        return;
      }
      if (*psVar7 == 0x7d) {
        in_XMM0_Da = FUN_18064a850(param_2,psVar7);
      }
      else {
        if (*psVar7 != 0x3a) goto code_r0x000180649a0c;
        psVar7 = (short *)FUN_18064a920(param_2,psVar7 + 1,psVar2);
        in_XMM0_Da = extraout_XMM0_Da_00;
        if ((psVar7 == psVar2) || (*psVar7 != 0x7d)) {
          puVar8 = &UNK_1807c9ff0;
          goto code_r0x000180649a1c;
        }
      }
    }
    psVar3 = psVar7 + 1;
  } while( true );
}

