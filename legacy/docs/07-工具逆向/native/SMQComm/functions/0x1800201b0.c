// rea decompile_all
// name: FUN_1800201b0
// address: 0x1800201b0
// body: available
// range: 0x1800201b0-0x180020337 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_1800201b0(undefined8 *param_1,longlong param_2)

{
  ulonglong uVar1;
  short *psVar2;
  short *psVar3;
  undefined8 *puVar4;
  longlong lVar5;
  short *psVar6;
  longlong local_38;
  longlong local_30;
  
  psVar3 = (short *)*param_1;
  psVar2 = psVar3 + param_1[1];
  local_38 = param_2;
  do {
    if (psVar3 == psVar2) {
      return;
    }
    psVar6 = psVar3;
    if (*psVar3 != 0x7b) {
      while (*psVar6 != 0x7b) {
        psVar6 = psVar6 + 1;
        if (psVar6 == psVar2) {
          if (psVar3 == psVar2) {
            return;
          }
          FUN_180020970(&local_38,psVar3,psVar2);
          return;
        }
      }
      if (psVar3 != psVar6) {
        FUN_180020970(&local_38,psVar3,psVar6);
      }
    }
    psVar6 = psVar6 + 1;
    if (psVar6 == psVar2) goto LAB_180020318;
    if ((char)*psVar6 == '}') {
      FUN_180007260(param_2);
      FUN_180020bb0(param_2,psVar6);
    }
    else if (*psVar6 == 0x7b) {
      puVar4 = *(undefined8 **)(param_2 + 0x18);
      lVar5 = puVar4[2];
      uVar1 = lVar5 + 1;
      if ((ulonglong)puVar4[3] < uVar1) {
        (**(code **)*puVar4)(puVar4,uVar1);
      }
      puVar4[2] = uVar1;
      memmove((void *)(puVar4[1] + lVar5 * 2),psVar6,2);
      *(undefined8 **)(param_2 + 0x18) = puVar4;
    }
    else {
      local_30 = param_2;
      psVar6 = (short *)FUN_180020e40(psVar6,psVar2,&local_30);
      if (psVar6 == psVar2) {
LAB_180020318:
        FUN_1800023b0();
        return;
      }
      if (*psVar6 == 0x7d) {
        FUN_180020bb0(param_2,psVar6);
      }
      else if (((*psVar6 != 0x3a) ||
               (psVar6 = (short *)FUN_180020cb0(param_2,psVar6 + 1,psVar2), psVar6 == psVar2)) ||
              (*psVar6 != 0x7d)) goto LAB_180020318;
    }
    psVar3 = psVar6 + 1;
  } while( true );
}

