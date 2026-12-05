// rea decompile_all
// name: FUN_1800229b0
// address: 0x1800229b0
// body: available
// range: 0x1800229b0-0x180022a9b inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_1800229b0(longlong *param_1,char param_2)

{
  char *pcVar1;
  uint uVar2;
  longlong lVar3;
  undefined8 *puVar4;
  short *psVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  char *local_28;
  ulonglong local_20;
  
  local_28 = "false";
  if (param_2 != '\0') {
    local_28 = "true";
  }
  uVar8 = 0;
  uVar7 = uVar8;
  if (*local_28 != '\0') {
    uVar7 = 0xffffffffffffffff;
    do {
      uVar7 = uVar7 + 1;
    } while (local_28[uVar7] != '\0');
  }
  lVar3 = param_1[2];
  if (lVar3 == 0) {
    puVar4 = (undefined8 *)*param_1;
    lVar3 = puVar4[2];
    uVar6 = lVar3 + uVar7;
    if ((ulonglong)puVar4[3] < uVar6) {
      (**(code **)*puVar4)(puVar4,uVar6);
    }
    puVar4[2] = uVar6;
    psVar5 = (short *)(puVar4[1] + lVar3 * 2);
    uVar6 = (longlong)(local_28 + uVar7) - (longlong)local_28;
    if (local_28 + uVar7 < local_28) {
      uVar6 = uVar8;
    }
    if (uVar6 != 0) {
      do {
        pcVar1 = local_28 + uVar8;
        uVar8 = uVar8 + 1;
        *psVar5 = (short)*pcVar1;
        psVar5 = psVar5 + 1;
      } while (uVar8 != uVar6);
    }
    return;
  }
  uVar2 = *(uint *)(lVar3 + 0xc);
  local_20 = uVar7;
  if ((-1 < (int)uVar2) && (uVar2 < uVar7)) {
    local_20 = (ulonglong)uVar2;
  }
  FUN_180024ad0(param_1,lVar3,&local_28);
  return;
}

